// components/Navbar.tsx
import React from 'react';
import { useTranslations } from 'next-intl';
import { useRouter } from 'next/navigation'
import Link from 'next/link';
import styles from './Navbar.module.css';
import { LogOut } from '@/utils/Controllers/SecurityController'
import { RemoveToken } from '@/utils/Security/AuthManager'

const Navbar: React.FC = () => {

    const router = useRouter();
    const t = useTranslations();

    const logout = (event: any) => {
        event.preventDefault();

        try {
            LogOut()
                .then(isSuccessfull => {

                    if (isSuccessfull) {

                        RemoveToken();
                        router.push('/', { scroll: false });
                    }

                }).catch(e => {
                    console.log("The server was unable to complete your request. Please try again later.");
                });
        } catch (error) {
            console.error('Error making API call:', error);
        };
    }


  return (
    <nav className={styles.navbar}>
      <div className={styles.links}>
        <h2 className={styles.brand}>
          <Link
            className='mainTxt'
            href="/Course/Create"
            prefetch={true}
            onClick={(event) => {
              if (event.metaKey || event.ctrlKey || event.shiftKey || event.altKey || event.button !== 0) {
                return;
              }

              event.preventDefault();
              router.push('/Course/Create');
            }}
          >
            Fluente
          </Link>
        </h2>
      </div>
      <ul className={styles.links}>
        <li>
          <Link className='mainTxt' href="/Course/CourseList" prefetch={true}>{t('nav.courses')}</Link>
        </li>
        <li>
          <Link className='mainTxt' href="/Profile/Overview">{t('nav.profile')}</Link>
        </li>
        <li>
          <button type="button" onClick={logout} className={`${styles.linkButton} mainTxt`}>{t('nav.logout')}</button>
        </li>
      </ul>
    </nav>
  );
};

export default Navbar;
