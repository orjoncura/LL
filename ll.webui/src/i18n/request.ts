import {getRequestConfig} from 'next-intl/server';
import {cookies} from 'next/headers';
import {normalizeLocale} from './locale';

export default getRequestConfig(async () => {
  const cookieStore = await cookies();
  const locale = normalizeLocale(cookieStore.get('NEXT_LOCALE')?.value);

  return {
    locale,
    messages: (await import(`../../messages/${locale}.json`)).default
  };
});
