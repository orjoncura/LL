"use client";

import React, {useState, useRef, useEffect} from 'react';
import Navbar from '@/components/Navbar/Navbar';
import SpinnerOverlay from '@/components/Spinner/SpinnerOverlay';
import FeedbackView from '@/components/Feedback/FeedbackView';
import Link from 'next/link';
import { useTranslations } from 'next-intl';

import { GetWordCountByDifficulty} from '@/utils/Controllers/CourseController'
import { ResetPassword, GetProfileDetails } from '@/utils/Controllers/SecurityController'
import { ProfileViewModel } from '@/utils/Models/models';
import { ImportanceRatingEnum } from '@/utils/Models/Enums';
import { IsValidEmail } from "@/utils/Security/Validators";

import './page.css'; 

export default function Overview() {

    const t = useTranslations();
    const [profile, setProfile] = useState<ProfileViewModel | null>(null);  
    const [loading, setLoading] = useState(false);
    const feedbackViewRef = useRef<any>(null); 
    const [fbTitle, setfbhTitle] = useState('');
    const [fbBody, setfbhBody] = useState('');
    const [onFeedBackViewClick, setOnFeedBackViewClick] = useState<(() => void) | undefined>(undefined);
    const [easyWordsLearned, setEasyWordsLearned] = useState<number>(0);
    const [mediumWordsLearned, setMediumWordsLearned] = useState<number>(0);
    const [hardWordsLearned, setHardWordsLearned] = useState<number>(0);

    const showFeedback = (title: string, body:string, onClick?: Function) => {
        if (feedbackViewRef.current) {

            setfbhTitle(title);
            setfbhBody(body);
            setOnFeedBackViewClick(() => onClick); 

            feedbackViewRef.current.open();
        }
    };

    let hasFetchedData = false;
    useEffect(() => {

      if(hasFetchedData == false){
        hasFetchedData = true;

        setLoading(true);

        GetProfileDetails()
        .then((profileViewModel: ProfileViewModel) => {
  
          if(profileViewModel == null || profileViewModel == undefined)
            return;
  
          setProfile(profileViewModel);
          const languageId = profileViewModel.languageFromId;
          if (languageId > 0) {
            GetWordCountByDifficulty(languageId, ImportanceRatingEnum.Low)
              .then(wordCount => setEasyWordsLearned(wordCount));
            GetWordCountByDifficulty(languageId, ImportanceRatingEnum.Medium)
              .then(wordCount => setMediumWordsLearned(wordCount));
            GetWordCountByDifficulty(languageId, ImportanceRatingEnum.High)
              .then(wordCount => setHardWordsLearned(wordCount));
          }
        }).finally(() => {setLoading(false)});

      }
    }, []);

    const handleSubmit = (event:any) => {
        event.preventDefault();

        if(profile == null)  return;

        try {
            if(IsValidEmail(profile?.email)) {

                setLoading(true);
                ResetPassword(profile?.email)
                    .then(isSuccessfull => { 

                        if(isSuccessfull) {

                            showFeedback(t('common.success'), t('reset.successBody'));
                            
                        }else{
                            showFeedback(t('common.error'), t('common.requestError'));
                        }
                        
                        setLoading(false);
                    }).catch(e => { 
                        setLoading(false); 
                        showFeedback(t('common.error'), t('common.serverError'));
                    });
            }else {
                showFeedback(t('reset.invalidEmail'), t('reset.invalidEmailBody')); 
            }
        } catch (error) {
            console.error('Error making API call:', error);
        }
    };
            
    return (
      <div>

        <Navbar /> 

        <div className="container-flex">
          <div className="container" style={{ width: "350px" }} >
            <div className='glow-frame' style={{ marginBottom: "25%" }}>
                <div style={{ textAlign: 'center', marginTop: '1rem' }}>
                  <b className='mainTxt'>{profile?.email}</b>
                  <br></br>
                  <br></br>
                  <b className='mainTxt'>{t('profile.joined', { date: profile?.dateCreated.asString ?? '' })}</b>
                  <br></br>
                  <br></br>
                </div> 
                <div className="profile-actions">
                  <button className="mainBtn w-100" onClick={handleSubmit}>{t('profile.resetPassword')}</button>
                  <Link href="/Profile/Languages" className="mainBtn w-100 button-link">{t('profile.languages')}</Link>
                </div>
              </div>

              <div className="words-learned" > 
                <Link className='mainTxt' href="/Profile/WordsLearned/3"> {t('profile.easy', { count: easyWordsLearned })}</Link>
              </div>

              <div className="words-learned" > 
                <Link className='mainTxt' href="/Profile/WordsLearned/2"> {t('profile.medium', { count: mediumWordsLearned })}</Link>
              </div>

              <div className="words-learned" > 
                <Link className='mainTxt' href="/Profile/WordsLearned/1"> {t('profile.hard', { count: hardWordsLearned })}</Link>
              </div>
            </div>
        </div>

        <FeedbackView ref={feedbackViewRef} title={fbTitle} body={fbBody} onClick={onFeedBackViewClick} />
        {loading && <SpinnerOverlay />}
        
      </div>
    );
  };
