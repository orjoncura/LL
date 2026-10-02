'use client';

import { useEffect, useState } from 'react';
import { usePathname } from 'next/navigation';
import { GetToken } from '@/utils/Security/AuthManager'
import ServiceWorkerRegistration from './System/ServiceWorkerRegistration';
import CourseReadyWatcher from './System/CourseReadyWatcher';
import { SyncOfflineQueue } from '@/utils/Security/httpClient';
import { GetLanguagePairs } from '@/utils/Controllers/SecurityController';
import { localeFromKnownLanguage, normalizeLocale, setLocaleCookie } from '@/i18n/locale';

export default function ProtectedLayout({ children }: { children: React.ReactNode }) {
  const pathname = usePathname();
  const [hasMounted, setHasMounted] = useState(false);
  const [allowed, setAllowed] = useState(false);
  const [hasActiveLanguage, setHasActiveLanguage] = useState(false);

  useEffect(() => {
    setHasMounted(true);

    const handleOnline = () => { void SyncOfflineQueue(); };
    window.addEventListener('online', handleOnline);
    void SyncOfflineQueue();

    return () => window.removeEventListener('online', handleOnline);
  }, []);

  useEffect(() => {
    let cancelled = false;
    setAllowed(false);
    setHasActiveLanguage(false);

    const currentPath = pathname || window.location.pathname;
    const isPublicPage = currentPath === '/' || currentPath.startsWith('/Security');
    const isLanguagePage = currentPath === '/Profile/Languages';

    if (!GetToken()) {
      if (!isPublicPage)
        window.location.replace('/');

      if (!cancelled)
        setAllowed(isPublicPage);
      return () => { cancelled = true; };
    }

    GetLanguagePairs()
      .then(pairs => {
        if (cancelled)
          return;

        const active = Array.isArray(pairs) ? pairs.find(pair => pair.isActive) : undefined;
        if (!active) {
          if (!isLanguagePage)
            window.location.replace('/Profile/Languages');
          else
            setAllowed(true);
          return;
        }

        setHasActiveLanguage(true);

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
      .catch(() => {
        if (cancelled)
          return;

        // Fail closed: without a confirmed language pair, only Languages is reachable.
        if (!isLanguagePage)
          window.location.replace('/Profile/Languages');
        else
          setAllowed(true);
      });

    return () => { cancelled = true; };
  }, [pathname]);

  if (!hasMounted || !allowed) return null; 

  const signedIn = !!GetToken();

  return <>
    <ServiceWorkerRegistration/>
    {signedIn && hasActiveLanguage && <CourseReadyWatcher />}
    {children}
  </>;
}
