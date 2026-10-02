'use client';

import { useEffect, useState } from 'react';
import { GetToken } from '@/utils/Security/AuthManager'
import ServiceWorkerRegistration from './System/ServiceWorkerRegistration';
import CourseReadyWatcher from './System/CourseReadyWatcher';
import { SyncOfflineQueue } from '@/utils/Security/httpClient';
import { GetLanguagePairs } from '@/utils/Controllers/SecurityController';
import { localeFromKnownLanguage, normalizeLocale, setLocaleCookie } from '@/i18n/locale';

export default function ProtectedLayout({ children }: { children: React.ReactNode }) {
  const [hasMounted, setHasMounted] = useState(false);
  const [allowed, setAllowed] = useState(false);

  useEffect(() => {
    setHasMounted(true);

    const handleOnline = () => { void SyncOfflineQueue(); };
    window.addEventListener('online', handleOnline);
    void SyncOfflineQueue();

    const currentPath = window.location.pathname;
    const isPublicPage = currentPath === '/' || currentPath.startsWith('/Security');
    const isLanguagePage = currentPath === '/Profile/Languages';

    if (!GetToken()) {
      if (!isPublicPage)
        window.location.replace('/');

      setAllowed(isPublicPage);
      return () => window.removeEventListener('online', handleOnline);
    }

    GetLanguagePairs()
      .then(pairs => {
        const active = Array.isArray(pairs) ? pairs.find(pair => pair.isActive) : undefined;
        if (!active) {
          if (!isLanguagePage)
            window.location.replace('/Profile/Languages');
          else
            setAllowed(true);
          return;
        }

        // languageToId is the language the user knows (UI locale).
        const locale = localeFromKnownLanguage(active.languageToId);
        const current = normalizeLocale(document.cookie.split('; ').find(item => item.startsWith('NEXT_LOCALE='))?.split('=')[1]);
        if (current !== locale) {
          setLocaleCookie(locale);
          window.location.reload();
          return;
        }

        setAllowed(true);
      })
      .catch(() => setAllowed(true));

    return () => window.removeEventListener('online', handleOnline);
  }, []);

  if (!hasMounted || !allowed) return null; 

  const signedIn = !!GetToken();

  return <>
    <ServiceWorkerRegistration/>
    {signedIn && <CourseReadyWatcher />}
    {children}
  </>;
}
