import {getRequestConfig} from 'next-intl/server';
import {cookies, headers} from 'next/headers';
import {localeFromAcceptLanguage, normalizeLocale} from './locale';

export default getRequestConfig(async () => {
  const cookieStore = await cookies();
  const cookieValue = cookieStore.get('NEXT_LOCALE')?.value;
  const hasSelectedLocale = Boolean(cookieValue) && normalizeLocale(cookieValue) === cookieValue;

  const locale = hasSelectedLocale
    ? normalizeLocale(cookieValue)
    : localeFromAcceptLanguage((await headers()).get('accept-language'));

  return {
    locale,
    messages: (await import(`../../messages/${locale}.json`)).default
  };
});
