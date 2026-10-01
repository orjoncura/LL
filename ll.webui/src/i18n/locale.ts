import { LanguageEnum } from '@/utils/Models/Enums';

export type AppLocale = 'en' | 'es' | 'sq';

const languageNames: Record<AppLocale, Record<number, string>> = {
  en: {
    [LanguageEnum.Albanian]: 'Albanian',
    [LanguageEnum.Arabic]: 'Arabic',
    [LanguageEnum.Bengali]: 'Bengali',
    [LanguageEnum.Chinese]: 'Chinese',
    [LanguageEnum.Dutch]: 'Dutch',
    [LanguageEnum.English]: 'English',
    [LanguageEnum.French]: 'French',
    [LanguageEnum.German]: 'German',
    [LanguageEnum.Greek]: 'Greek',
    [LanguageEnum.Hebrew]: 'Hebrew',
    [LanguageEnum.Hindi]: 'Hindi',
    [LanguageEnum.Indonesian]: 'Indonesian',
    [LanguageEnum.Italian]: 'Italian',
    [LanguageEnum.Japanese]: 'Japanese',
    [LanguageEnum.Korean]: 'Korean',
    [LanguageEnum.Malay]: 'Malay',
    [LanguageEnum.Persian]: 'Persian',
    [LanguageEnum.Polish]: 'Polish',
    [LanguageEnum.Portuguese]: 'Portuguese',
    [LanguageEnum.Romanian]: 'Romanian',
    [LanguageEnum.Russian]: 'Russian',
    [LanguageEnum.Spanish]: 'Spanish',
    [LanguageEnum.Swahili]: 'Swahili',
    [LanguageEnum.Swedish]: 'Swedish',
    [LanguageEnum.Tamil]: 'Tamil',
    [LanguageEnum.Thai]: 'Thai',
    [LanguageEnum.Turkish]: 'Turkish',
    [LanguageEnum.Ukrainian]: 'Ukrainian',
    [LanguageEnum.Urdu]: 'Urdu',
    [LanguageEnum.Vietnamese]: 'Vietnamese'
  },
  es: {
    [LanguageEnum.Albanian]: 'Albanés',
    [LanguageEnum.Arabic]: 'Árabe',
    [LanguageEnum.Bengali]: 'Bengalí',
    [LanguageEnum.Chinese]: 'Chino',
    [LanguageEnum.Dutch]: 'Neerlandés',
    [LanguageEnum.English]: 'Inglés',
    [LanguageEnum.French]: 'Francés',
    [LanguageEnum.German]: 'Alemán',
    [LanguageEnum.Greek]: 'Griego',
    [LanguageEnum.Hebrew]: 'Hebreo',
    [LanguageEnum.Hindi]: 'Hindi',
    [LanguageEnum.Indonesian]: 'Indonesio',
    [LanguageEnum.Italian]: 'Italiano',
    [LanguageEnum.Japanese]: 'Japonés',
    [LanguageEnum.Korean]: 'Coreano',
    [LanguageEnum.Malay]: 'Malayo',
    [LanguageEnum.Persian]: 'Persa',
    [LanguageEnum.Polish]: 'Polaco',
    [LanguageEnum.Portuguese]: 'Portugués',
    [LanguageEnum.Romanian]: 'Rumano',
    [LanguageEnum.Russian]: 'Ruso',
    [LanguageEnum.Spanish]: 'Español',
    [LanguageEnum.Swahili]: 'Suajili',
    [LanguageEnum.Swedish]: 'Sueco',
    [LanguageEnum.Tamil]: 'Tamil',
    [LanguageEnum.Thai]: 'Tailandés',
    [LanguageEnum.Turkish]: 'Turco',
    [LanguageEnum.Ukrainian]: 'Ucraniano',
    [LanguageEnum.Urdu]: 'Urdu',
    [LanguageEnum.Vietnamese]: 'Vietnamita'
  },
  sq: {
    [LanguageEnum.Albanian]: 'Shqip',
    [LanguageEnum.Arabic]: 'Arabisht',
    [LanguageEnum.Bengali]: 'Bengalisht',
    [LanguageEnum.Chinese]: 'Kinezisht',
    [LanguageEnum.Dutch]: 'Holandisht',
    [LanguageEnum.English]: 'Anglisht',
    [LanguageEnum.French]: 'Frëngjisht',
    [LanguageEnum.German]: 'Gjermanisht',
    [LanguageEnum.Greek]: 'Greqisht',
    [LanguageEnum.Hebrew]: 'Hebraisht',
    [LanguageEnum.Hindi]: 'Indisht',
    [LanguageEnum.Indonesian]: 'Indonezisht',
    [LanguageEnum.Italian]: 'Italisht',
    [LanguageEnum.Japanese]: 'Japonisht',
    [LanguageEnum.Korean]: 'Koreanisht',
    [LanguageEnum.Malay]: 'Malajisht',
    [LanguageEnum.Persian]: 'Persisht',
    [LanguageEnum.Polish]: 'Polonisht',
    [LanguageEnum.Portuguese]: 'Portugalisht',
    [LanguageEnum.Romanian]: 'Rumanisht',
    [LanguageEnum.Russian]: 'Rusisht',
    [LanguageEnum.Spanish]: 'Spanjisht',
    [LanguageEnum.Swahili]: 'Suahilisht',
    [LanguageEnum.Swedish]: 'Suedisht',
    [LanguageEnum.Tamil]: 'Tamilisht',
    [LanguageEnum.Thai]: 'Tajlandisht',
    [LanguageEnum.Turkish]: 'Turqisht',
    [LanguageEnum.Ukrainian]: 'Ukrainisht',
    [LanguageEnum.Urdu]: 'Urduisht',
    [LanguageEnum.Vietnamese]: 'Vietnamisht'
  }
};

export function languageName(languageId: number, locale: string): string {
  return languageNames[normalizeLocale(locale)][languageId] ?? '';
}

export function normalizeLocale(value?: string | null): AppLocale {
  if (value === 'es' || value === 'sq')
    return value;

  return 'en';
}

export function localeFromKnownLanguage(languageFromId: number): AppLocale {
  if (languageFromId === LanguageEnum.Spanish)
    return 'es';

  if (languageFromId === LanguageEnum.Albanian)
    return 'sq';

  return 'en';
}

export function setLocaleCookie(locale: AppLocale) {
  document.cookie = `NEXT_LOCALE=${locale}; path=/; max-age=31536000`;
}
