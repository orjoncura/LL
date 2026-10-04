"use client"

import React, {useState, useRef, useEffect} from 'react';
import { Authenticate, GetLanguagePairs} from '@/utils/Controllers/SecurityController'
import { StoreToken } from '@/utils/Security/AuthManager'
import { getEnv } from '@/utils/Models/EnvironmentVariables';
import { IsValidEmail, IsValidPassword } from "@/utils/Security/Validators";
import { TokenViewModel } from '@/utils/Models/models';
import { useTranslations } from 'next-intl';
import { applyKnownLocaleIfNeeded } from '@/i18n/locale';
import './LoginPage.css';
import Link from 'next/link';
import { Eye, EyeOff } from 'lucide-react';

import FeedbackView from '../components/Feedback/FeedbackView';
import SpinnerOverlay from '../components/Spinner/SpinnerOverlay';

export default function Login() {
    const t = useTranslations();
    const [loading, setLoading] = useState(false);
    const feedbackViewRef = useRef<any>(null); 
    const [fbTitle, setfbhTitle] = useState('');
    const [fbBody, setfbhBody] = useState('');
    const [email, setEmail] = useState('');
    const [password, setPassword] = useState('');
    const [showPassword, setShowPassword] = useState(false);
    const [onFeedBackViewClick, setOnFeedBackViewClick] = useState<(() => void) | undefined>(undefined);

    useEffect(() => { console.log("Version:" + getEnv().Version)}, []);

    const showFeedback = (title: string, body:string, onClick?: Function) => {
        if (feedbackViewRef.current) {

            setfbhTitle(title);
            setfbhBody(body);
            setOnFeedBackViewClick(() => onClick); 

            feedbackViewRef.current.open();
        }
    };

  const handleLogin = (e: React.FormEvent) => {
    e.preventDefault();

    try {
        if (IsValidEmail(email) == false) {

            showFeedback(t('common.error'), t('login.invalidEmail'));
            return;
        }

        if (IsValidPassword(password) == false) {

            showFeedback(t('common.error'), t('login.invalidPassword'));
            return;
        }

        setLoading(true);
        Authenticate(email, password)
            .then((tokenModel: TokenViewModel) => {

                if (tokenModel.token != null && tokenModel.token.length > 1) {

                    StoreToken(tokenModel.token);
                    GetLanguagePairs()
                        .then(pairs => {
                            const active = Array.isArray(pairs) ? pairs.find(pair => pair.isActive) : undefined;
                            if (!active) {
                                window.location.assign('/Profile/Languages');
                                return;
                            }

                            applyKnownLocaleIfNeeded(active.languageToId);
                            window.location.assign('/Course/Create');
                        })
                        .catch(() => {
                            window.location.assign('/Profile/Languages');
                        });
                    return;

                } else {
                    showFeedback(t('common.error'), t('login.mismatch'));
                }

                setLoading(false);
            }).catch(e => {
                setLoading(false);
                    showFeedback(t('common.error'), t('common.serverError'));
            });
        

    } catch (error) {
        console.error('Error making API call:', error);
    };
  };

  const handleCreateAccount = () => {
    console.log('Create account clicked');
  };

  return (
    <div className="login-container">
      <div className="login-wrapper">
        <div className="login-card">
          <h1 className="login-title">{t('login.welcome')}</h1>
          <p className="login-subtitle">{t('login.subtitle')}</p>

          <form onSubmit={handleLogin} className="login-form">
            <div className="form-group">
              <label htmlFor="email" className="form-label">
                {t('login.email')}
              </label>
              <input
                id="email"
                type="email"
                value={email}
                onChange={(e) => setEmail(e.target.value)}
                className="form-input"
                placeholder={t('login.emailPlaceholder')}
                required
              />
            </div>

            <div className="form-group">
              <label htmlFor="password" className="form-label">
                {t('login.password')}
              </label>
              <div className="password-input-wrapper">
                <input
                  id="password"
                  type={showPassword ? 'text' : 'password'}
                  value={password}
                  onChange={(e) => setPassword(e.target.value)}
                  className="form-input password-input"
                  placeholder={t('login.passwordPlaceholder')}
                  required
                />
                <button
                  type="button"
                  className="password-toggle"
                  onClick={() => setShowPassword((prev) => !prev)}
                  aria-label={showPassword ? t('login.hidePassword') : t('login.showPassword')}
                  aria-pressed={showPassword}
                >
                  {showPassword ? <EyeOff size={20} /> : <Eye size={20} />}
                </button>
              </div>
            </div>

            <div className="forgot-password-wrapper">
                <Link href="/Security/ResetPassword" className='mainLink'>{t('login.forgot')}</Link>
            </div>

            <button type="submit" className="mainBtn">
              {t('login.signIn')}
            </button>
          </form>

          <div className="create-account-section">
            <p className="create-account-text">{t('login.noAccount')}</p>
            <Link href="/Security/RegisterUser" className="mainBtn w-100 button-link">
                  {t('login.create')}
            </Link>
          </div>
          
        </div>
      </div>
    {loading && <SpinnerOverlay />}
    <FeedbackView ref={feedbackViewRef} title={fbTitle} body={fbBody} onClick={onFeedBackViewClick} />
    </div>
  );
}