"use client";

import { useEffect, useMemo, useRef, useState } from 'react';
import { LanguageOptionViewModel } from '@/utils/Models/models';

type LanguageSelectProps = {
  label: string;
  searchLabel: string;
  languages: LanguageOptionViewModel[];
  value: number;
  excludeId?: number;
  onChange: (languageId: number) => void;
};

export default function LanguageSelect({ label, searchLabel, languages, value, excludeId = 0, onChange }: LanguageSelectProps) {
  const [query, setQuery] = useState('');
  const listRef = useRef<HTMLDivElement>(null);
  const options = useMemo(
    () => languages.filter(language => language.id !== excludeId),
    [languages, excludeId]
  );
  const selected = options.find(language => language.id === value);

  const matches = useMemo(() => {
    const text = query.trim().toLowerCase();
    if (text.length === 0)
      return options;

    return options.filter(language => language.name.toLowerCase().includes(text));
  }, [options, query]);

  useEffect(() => {
    const list = listRef.current;
    const selectedOption = list?.querySelector<HTMLElement>('[data-selected="true"]');
    if (!list || !selectedOption)
      return;

    const top = selectedOption.offsetTop;
    const bottom = top + selectedOption.offsetHeight;
    if (top < list.scrollTop)
      list.scrollTop = top;
    else if (bottom > list.scrollTop + list.clientHeight)
      list.scrollTop = bottom - list.clientHeight;
  }, [selected?.id]);

  return (
    <div style={{ marginBottom: '1rem' }}>
      <label className="mainTxt">{label}</label>
      <input
        type="search"
        className="form-control mainTxt"
        placeholder={searchLabel}
        value={query}
        onChange={(event) => setQuery(event.target.value)}
        aria-label={searchLabel}
      />
      <div ref={listRef} style={{ position: 'relative', maxHeight: '180px', overflowY: 'auto', border: '1px solid #ced4da', marginTop: '0.25rem' }}>
        {matches.map(language => {
          const isSelected = language.id === selected?.id;
          return (
            <button
              key={language.id}
              type="button"
              className="mainTxt"
              data-selected={isSelected ? 'true' : 'false'}
              onClick={() => onChange(language.id)}
              style={{
                display: 'block',
                width: '100%',
                textAlign: 'left',
                border: 0,
                background: isSelected ? '#e7f1ff' : 'transparent',
                padding: '0.4rem 0.6rem'
              }}
            >
              {language.name}
            </button>
          );
        })}
      </div>
    </div>
  );
}
