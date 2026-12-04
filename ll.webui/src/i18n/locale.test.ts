import { describe, it, expect, beforeEach } from 'vitest';
import {
  applyKnownLocaleIfNeeded,
  languageName,
  localeFromAcceptLanguage,
  localeFromKnownLanguage,
  normalizeLocale,
  setLocaleCookie,
} from './locale';
import { LanguageEnum } from '@/utils/Models/Enums';

describe('normalizeLocale', () => {
  it('keeps known locales and falls back to en', () => {
    expect(normalizeLocale('fr')).toBe('fr');
    expect(normalizeLocale('nope')).toBe('en');
    expect(normalizeLocale(null)).toBe('en');
  });
});

describe('localeFromAcceptLanguage', () => {
  it('picks the highest quality supported language', () => {
    expect(localeFromAcceptLanguage('fr-FR,fr;q=0.9,en;q=0.8')).toBe('fr');
    expect(localeFromAcceptLanguage('xx-YY,en-US;q=0.5')).toBe('en');
    expect(localeFromAcceptLanguage(null)).toBe('en');
  });
});

describe('localeFromKnownLanguage / languageName', () => {
  it('maps language ids', () => {
    expect(localeFromKnownLanguage(LanguageEnum.Spanish)).toBe('es');
    expect(localeFromKnownLanguage(9999)).toBe('en');
    expect(languageName(LanguageEnum.English, 'en')).toBe('English');
  });
});

describe('cookie helpers', () => {
  beforeEach(() => {
    Object.defineProperty(document, 'cookie', {
      configurable: true,
      writable: true,
      value: '',
    });
  });

  it('sets the locale cookie', () => {
    setLocaleCookie('de');
    expect(document.cookie).toContain('NEXT_LOCALE=de');
  });

  it('applies known locale only when cookie differs', () => {
    document.cookie = 'NEXT_LOCALE=en';
    expect(applyKnownLocaleIfNeeded(LanguageEnum.English)).toBe(false);

    document.cookie = 'NEXT_LOCALE=en';
    expect(applyKnownLocaleIfNeeded(LanguageEnum.French)).toBe(true);
  });
});
