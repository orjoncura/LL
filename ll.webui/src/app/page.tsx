"use client"

import React, {useState, useRef, useEffect} from 'react';
import { Authenticate, GetLanguagePairs} from '@/utils/Controllers/SecurityController'
import { StoreToken } from '@/utils/Security/AuthManager'
import { getEnv } from '@/utils/Models/EnvironmentVariables';
import { IsValidEmail, IsValidPassword } from "@/utils/Security/Validators";
import { TokenViewModel } from '@/utils/Models/models';
import { useRouter } from 'next/navigation'
import { useTranslations } from 'next-intl';
import './LoginPage.css';
import Link from 'next/link';

import FeedbackView from '../components/Feedback/FeedbackView';
import SpinnerOverlay from '../components/Spinner/SpinnerOverlay';

export default function Login() {
    const router = useRouter()
    const t = useTranslations();
    const [loading, setLoading] = useState(false);
    const feedbackViewRef = useRef<any>(null); 
    const [fbTitle, setfbhTitle] = useState('');
    const [fbBody, setfbhBody] = useState('');
    const [email, setEmail] = useState('');
    const [password, setPassword] = useState('');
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
                            router.push(active ? '/Course/Create' : '/Profile/Languages', { scroll: false });
                        })
                        .catch(() => {
                            router.push('/Profile/Languages', { scroll: false });
                        })
                        .finally(() => setLoading(false));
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
              <input
                id="password"
                type="password"
                value={password}
                onChange={(e) => setPassword(e.target.value)}
                className="form-input"
                placeholder={t('login.passwordPlaceholder')}
                required
              />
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