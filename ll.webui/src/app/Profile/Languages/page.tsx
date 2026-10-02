"use client";

import { useEffect, useMemo, useState } from 'react';
import { useLocale, useTranslations } from 'next-intl';
import { Container, Row, Col, Button } from 'react-bootstrap';
import Navbar from '@/components/Navbar/Navbar';
import SpinnerOverlay from '@/components/Spinner/SpinnerOverlay';
import LanguageSelect from '@/components/Languages/LanguageSelect';
import { useRouter } from 'next/navigation';
import { AddLanguagePair, ActivateLanguagePair, GetLanguagePairs, GetLanguages, LogOut } from '@/utils/Controllers/SecurityController';
import { LanguageOptionViewModel, UserLanguageViewModel } from '@/utils/Models/models';
import { RemoveToken } from '@/utils/Security/AuthManager';
import { languageName, localeFromKnownLanguage, normalizeLocale, setLocaleCookie } from '@/i18n/locale';
import './page.css';

export default function LanguagesPage() {
  const t = useTranslations();
  const locale = useLocale();
  const router = useRouter();
  const [loading, setLoading] = useState(true);
  const [languages, setLanguages] = useState<LanguageOptionViewModel[]>([]);
  const [pairs, setPairs] = useState<UserLanguageViewModel[]>([]);
  const [languageFromId, setLanguageFromId] = useState(0);
  const [languageToId, setLanguageToId] = useState(0);
  const [message, setMessage] = useState('');

  const applyKnownLocale = (knownLanguageId: number) => {
    const nextLocale = localeFromKnownLanguage(knownLanguageId);
    const cookieValue = document.cookie.split('; ').find(item => item.startsWith('NEXT_LOCALE='))?.split('=')[1];
    if (normalizeLocale(cookieValue) === nextLocale)
      return false;

    setLocaleCookie(nextLocale);
    return true;
  };

  const load = () => {
    setLoading(true);
    Promise.all([GetLanguages(), GetLanguagePairs()])
      .then(([languageList, pairList]) => {
        const nextLanguages = Array.isArray(languageList) ? languageList : [];
        const nextPairs = Array.isArray(pairList) ? pairList : [];
        setLanguages(nextLanguages);
        setPairs(nextPairs);

        const active = nextPairs.find(pair => pair.isActive);
        if (active) {
          setLanguageFromId(active.languageFromId);
          setLanguageToId(active.languageToId);
          if (applyKnownLocale(active.languageToId)) {
            window.location.reload();
            return;
          }
        }
      })
      .finally(() => setLoading(false));
  };

  useEffect(() => {
    load();
  }, []);

  const activePair = pairs.find(pair => pair.isActive);
  const localizedLanguages = useMemo(
    () => languages
      .map(language => ({ ...language, name: languageName(language.id, locale) }))
      .sort((left, right) => left.name.localeCompare(right.name, locale)),
    [languages, locale]
  );

  const continueWith = (knownLanguageId: number) => {
    applyKnownLocale(knownLanguageId);
    window.location.assign('/Course/Create');
  };

  const savePair = () => {
    if (languageFromId === 0 || languageToId === 0) {
      setMessage(t('languages.required'));
      return;
    }

    if (languageFromId === languageToId) {
      setMessage(t('languages.same'));
      return;
    }

    if (activePair?.languageFromId === languageFromId && activePair.languageToId === languageToId) {
      continueWith(languageToId);
      return;
    }

    setLoading(true);
    AddLanguagePair(languageFromId, languageToId)
      .then(saved => {
        if (!saved) {
          setMessage(t('common.requestError'));
          setLoading(false);
          return;
        }

        continueWith(languageToId);
      })
      .catch(() => {
        setMessage(t('common.serverError'));
        setLoading(false);
      });
  };

  const activate = (pair: UserLanguageViewModel) => {
    if (pair.isActive)
      return;

    setLoading(true);
    ActivateLanguagePair(pair.id)
      .then(saved => {
        if (!saved) {
          setMessage(t('common.requestError'));
          setLoading(false);
          return;
        }

        continueWith(pair.languageToId);
      })
      .catch(() => {
        setMessage(t('common.serverError'));
        setLoading(false);
      });
  };

  const hasPair = pairs.some(pair => pair.isActive);

  const chooseKnown = (languageId: number) => {
    if (languageId === languageFromId)
      return;

    setLanguageToId(languageId);
  };

  const chooseLearn = (languageId: number) => {
    if (languageId === languageToId)
      return;

    setLanguageFromId(languageId);
  };

  const logout = () => {
    setLoading(true);
    LogOut()
      .then(isSuccessful => {
        if (!isSuccessful) {
          setMessage(t('common.requestError'));
          setLoading(false);
          return;
        }

        RemoveToken();
        router.push('/', { scroll: false });
      })
      .catch(() => {
        setMessage(t('common.serverError'));
        setLoading(false);
      });
  };

  return (
    <div>
      {hasPair && <Navbar />}
      <Container>
        <Row className="justify-content-md-center mt-5">
          <Col xs={12} md={6}>
            <h2 className="mainTxt text-center mb-4">{t('languages.title')}</h2>
            {!hasPair && <p className="mainTxt">{t('languages.required')}</p>}
            {message.length > 0 && <p className="mainTxt">{message}</p>}

            {pairs.length > 0 && (
              <>
                <h3 className="mainTxt">{t('languages.previous')}</h3>
                {pairs.map(pair => (
                  <div key={pair.id} style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center', gap: '0.5rem', marginBottom: '0.5rem', background: pair.isActive ? '#e7f1ff' : 'transparent', padding: '0.4rem 0.6rem' }}>
                    <span className="mainTxt">
                      <span style={{ display: 'block' }}>
                        {t('languages.learningLine', { learn: languageName(pair.languageFromId, locale) })}
                      </span>
                      <span style={{ display: 'block' }}>
                        {t('languages.knownLine', { known: languageName(pair.languageToId, locale) })}
                        {pair.isActive ? ` (${t('languages.active')})` : ''}
                      </span>
                    </span>
                    {!pair.isActive && (
                      <button type="button" className="mainBtn" onClick={() => activate(pair)}>
                        {t('languages.use')}
                      </button>
                    )}
                  </div>
                ))}
                <hr />
              </>
            )}

            <div className="language-card">
              <LanguageSelect
                label={t('languages.known')}
                searchLabel={t('languages.search')}
                languages={localizedLanguages}
                value={languageToId}
                excludeId={languageFromId}
                onChange={chooseKnown}
              />
              <LanguageSelect
                label={t('languages.learn')}
                searchLabel={t('languages.search')}
                languages={localizedLanguages}
                value={languageFromId}
                excludeId={languageToId}
                onChange={chooseLearn}
              />
              <Button variant="primary" className="mainBtn w-100" onClick={savePair}>
                {t('languages.add')}
              </Button>
              {!hasPair && (
                <Button variant="link" className="mainLink w-100 mt-3" onClick={logout}>
                  {t('nav.logout')}
                </Button>
              )}
            </div>
          </Col>
        </Row>
      </Container>
      {loading && <SpinnerOverlay />}
    </div>
  );
}
