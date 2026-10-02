#!/usr/bin/env python3
"""Generate messages/{locale}.json for every LanguageEnum via local Ollama."""

from __future__ import annotations

import json
import sys
import time
import urllib.error
import urllib.request
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
MESSAGES_DIR = ROOT / "messages"
EN_PATH = MESSAGES_DIR / "en.json"
OLLAMA_URL = "http://localhost:11434/api/generate"
MODEL = "gemma4:26b"

# LanguageEnum order (id, locale code, English name)
LANGUAGES = [
    (1, "sq", "Albanian"),
    (2, "ar", "Arabic"),
    (3, "bn", "Bengali"),
    (4, "zh", "Chinese"),
    (5, "nl", "Dutch"),
    (6, "en", "English"),
    (7, "fr", "French"),
    (8, "de", "German"),
    (9, "el", "Greek"),
    (10, "he", "Hebrew"),
    (11, "hi", "Hindi"),
    (12, "id", "Indonesian"),
    (13, "it", "Italian"),
    (14, "ja", "Japanese"),
    (15, "ko", "Korean"),
    (16, "ms", "Malay"),
    (17, "fa", "Persian"),
    (18, "pl", "Polish"),
    (19, "pt", "Portuguese"),
    (20, "ro", "Romanian"),
    (21, "ru", "Russian"),
    (22, "es", "Spanish"),
    (23, "sw", "Swahili"),
    (24, "sv", "Swedish"),
    (25, "ta", "Tamil"),
    (26, "th", "Thai"),
    (27, "tr", "Turkish"),
    (28, "uk", "Ukrainian"),
    (29, "ur", "Urdu"),
    (30, "vi", "Vietnamese"),
]

PLACEHOLDERS = ("{date}", "{count}", "{title}", "{learn}", "{known}", "{current}", "{total}")


def flatten_keys(obj, prefix=""):
    keys = set()
    if isinstance(obj, dict):
        for k, v in obj.items():
            path = f"{prefix}.{k}" if prefix else k
            if isinstance(v, dict):
                keys |= flatten_keys(v, path)
            else:
                keys.add(path)
    return keys


def collect_strings(obj, prefix=""):
    out = {}
    if isinstance(obj, dict):
        for k, v in obj.items():
            path = f"{prefix}.{k}" if prefix else k
            if isinstance(v, dict):
                out.update(collect_strings(v, path))
            else:
                out[path] = v
    return out


def placeholders_ok(en_obj, translated_obj) -> list[str]:
    errors = []
    en_strings = collect_strings(en_obj)
    tr_strings = collect_strings(translated_obj)
    for path, en_val in en_strings.items():
        if path not in tr_strings:
            continue
        tr_val = tr_strings[path]
        if not isinstance(tr_val, str):
            errors.append(f"{path}: not a string")
            continue
        for ph in PLACEHOLDERS:
            if ph in en_val and ph not in tr_val:
                errors.append(f"{path}: missing placeholder {ph}")
    return errors


def extract_json(text: str):
    text = text.strip()
    if text.startswith("```"):
        lines = text.splitlines()
        if lines and lines[0].startswith("```"):
            lines = lines[1:]
        if lines and lines[-1].strip() == "```":
            lines = lines[:-1]
        text = "\n".join(lines).strip()
    start = text.find("{")
    end = text.rfind("}")
    if start < 0 or end <= start:
        raise ValueError("No JSON object found in model response")
    return json.loads(text[start : end + 1])


def ollama_generate(prompt: str, num_predict: int = 8192) -> str:
    payload = {
        "model": MODEL,
        "prompt": prompt,
        "stream": False,
        "think": False,
        "options": {"temperature": 0.2, "num_predict": num_predict},
    }
    body = json.dumps(payload).encode()
    req = urllib.request.Request(
        OLLAMA_URL, data=body, headers={"Content-Type": "application/json"}
    )
    with urllib.request.urlopen(req, timeout=600) as resp:
        data = json.load(resp)
    return data.get("response") or ""


def translate_messages(en_text: str, language: str) -> dict:
    prompt = f"""Translate the following UI JSON from English to {language}.
Rules:
- Return ONLY valid JSON (no markdown fences, no commentary)
- Keep the exact same keys and nested structure
- Preserve placeholders exactly as written: {{date}}, {{count}}, {{title}}, {{learn}}, {{known}}, {{current}}, {{total}}
- Preserve the emoji 🔄 where it appears
- Use natural, idiomatic {language} suitable for a language-learning app UI

{en_text}
"""
    raw = ollama_generate(prompt)
    return extract_json(raw)


def translate_language_names(target_language: str) -> dict[int, str]:
    names = {lang_id: name for lang_id, _, name in LANGUAGES}
    prompt = f"""Translate these language names into {target_language}.
Return ONLY a JSON object mapping the numeric id (as a string key) to the translated language name.
Keep the same ids. Do not add commentary.

{json.dumps({str(k): v for k, v in names.items()}, ensure_ascii=False, indent=2)}
"""
    raw = ollama_generate(prompt, num_predict=2048)
    obj = extract_json(raw)
    result = {}
    for lang_id, _code, en_name in LANGUAGES:
        key = str(lang_id)
        value = obj.get(key) or obj.get(lang_id) or obj.get(en_name)
        if not value or not isinstance(value, str):
            raise ValueError(f"Missing language name for id {lang_id}")
        result[lang_id] = value
    return result


def write_locale_ts(all_names: dict[str, dict[int, str]]):
    codes = [code for _, code, _ in LANGUAGES]
    enum_lines = "\n".join(f"    [LanguageEnum.{name}]: '{code}'," for _, code, name in LANGUAGES)

    locale_union = " | ".join(f"'{c}'" for c in codes)

    names_blocks = []
    for _, code, _ in LANGUAGES:
        entries = all_names[code]
        inner = "\n".join(
            f"    [LanguageEnum.{name}]: {json.dumps(entries[lang_id], ensure_ascii=False)},"
            for lang_id, _c, name in LANGUAGES
        )
        names_blocks.append(f"  {code}: {{\n{inner}\n  }}")

    names_body = ",\n".join(names_blocks)

    content = f"""import {{ LanguageEnum }} from '@/utils/Models/Enums';

export type AppLocale = {locale_union};

const localeByLanguage: Record<number, AppLocale> = {{
{enum_lines}
}};

const languageNames: Record<AppLocale, Record<number, string>> = {{
{names_body}
}};

export function languageName(languageId: number, locale: string): string {{
  return languageNames[normalizeLocale(locale)][languageId] ?? '';
}}

export function normalizeLocale(value?: string | null): AppLocale {{
  if (value && value in languageNames)
    return value as AppLocale;

  return 'en';
}}

export function localeFromKnownLanguage(knownLanguageId: number): AppLocale {{
  return localeByLanguage[knownLanguageId] ?? 'en';
}}

export function setLocaleCookie(locale: AppLocale) {{
  document.cookie = `NEXT_LOCALE=${{locale}}; path=/; max-age=31536000`;
}}
"""
    out = ROOT / "src" / "i18n" / "locale.ts"
    out.write_text(content, encoding="utf-8")
    print(f"Wrote {out}")


def main():
    en_obj = json.loads(EN_PATH.read_text(encoding="utf-8"))
    en_text = json.dumps(en_obj, ensure_ascii=False, indent=2)
    en_keys = flatten_keys(en_obj)

    # Seed language names from existing locale files where possible
    all_names: dict[str, dict[int, str]] = {}
    existing_locale = ROOT / "src" / "i18n" / "locale.ts"
    # Always regenerate names via Ollama for consistency across all locales

    failed = []
    for lang_id, code, name in LANGUAGES:
        out_path = MESSAGES_DIR / f"{code}.json"
        if out_path.exists() and code in ("en", "es", "sq"):
            print(f"[skip messages] {code} ({name}) already exists")
        else:
            print(f"[messages] {code} ({name}) ...")
            ok = False
            for attempt in range(1, 4):
                try:
                    t0 = time.time()
                    translated = translate_messages(en_text, name)
                    elapsed = time.time() - t0
                    tr_keys = flatten_keys(translated)
                    missing = en_keys - tr_keys
                    extra = tr_keys - en_keys
                    ph_errors = placeholders_ok(en_obj, translated)
                    if missing or extra or ph_errors:
                        raise ValueError(
                            f"structure issues missing={sorted(missing)[:5]} "
                            f"extra={sorted(extra)[:5]} placeholders={ph_errors[:5]}"
                        )
                    out_path.write_text(
                        json.dumps(translated, ensure_ascii=False, indent=2) + "\n",
                        encoding="utf-8",
                    )
                    print(f"  wrote {out_path.name} in {elapsed:.1f}s (attempt {attempt})")
                    ok = True
                    break
                except Exception as exc:
                    print(f"  attempt {attempt} failed: {exc}", file=sys.stderr)
                    time.sleep(1)
            if not ok:
                failed.append(("messages", code, name))

        if code == "en":
            all_names[code] = {i: n for i, _, n in LANGUAGES}
            print(f"[names] {code}: using English source names")
            continue

        print(f"[names] {code} ({name}) ...")
        ok = False
        for attempt in range(1, 4):
            try:
                t0 = time.time()
                names = translate_language_names(name)
                elapsed = time.time() - t0
                all_names[code] = names
                print(f"  got {len(names)} names in {elapsed:.1f}s (attempt {attempt})")
                ok = True
                break
            except Exception as exc:
                print(f"  attempt {attempt} failed: {exc}", file=sys.stderr)
                time.sleep(1)
        if not ok:
            failed.append(("names", code, name))
            # fallback to English names so locale.ts still builds
            all_names[code] = {i: n for i, _, n in LANGUAGES}

    if len(all_names) == 30:
        write_locale_ts(all_names)
    else:
        print("Skipping locale.ts write; incomplete language names", file=sys.stderr)

    print("\nDone.")
    if failed:
        print("Failures:", failed, file=sys.stderr)
        sys.exit(1)


if __name__ == "__main__":
    main()
