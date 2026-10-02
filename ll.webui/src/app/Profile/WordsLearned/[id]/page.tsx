"use client";

import React, {useState, useEffect} from 'react';
import Navbar from '@/components/Navbar/Navbar';
import SpinnerOverlay from '@/components/Spinner/SpinnerOverlay';

import { GetWordsByDifficulty } from '@/utils/Controllers/CourseController'
import { GetProfileDetails } from '@/utils/Controllers/SecurityController'
import { WordViewModel } from '@/utils/Models/models';
import { useTranslations } from 'next-intl';
import { useParams } from 'next/navigation';

import './page.css'; 

export default function WordsLearned() {
  
    const t = useTranslations();
    const [loading, setLoading] = useState(false);
    const params = useParams<{ id: string; }>()
    const [words, setWords] = useState<WordViewModel[]>([]);

    let hasFetchedData = false;

    useEffect(() => {

      if(hasFetchedData == false){
        hasFetchedData = true;

        setLoading(true);

        var difficultyId = +params.id;
        GetProfileDetails()
        .then(profile => {
          if (!profile?.languageFromId)
            return [];
          return GetWordsByDifficulty(profile.languageFromId, difficultyId);
        })
        .then(words => setWords(Array.isArray(words) ? words : []))
        .finally(() => setLoading(false));
      }
    }, []);
    
    return (
      <div style={{ background: 'inherit' }} >
        <Navbar /> 

        <div className="container">
          <div className="word-page">
            <h1 className="title">{t('profile.vocabulary')}</h1>

            <div className="frame">
              <div className="grid-header">
                <div>{t('profile.word')}</div>
                <div>{t('profile.translation')}</div>
              </div>

              <div className="word-grid">
                {words.map((item) => (
                  <React.Fragment key={item.id}>
                    <div className="cell word">{item.name}</div>
                    <div className="cell translation">{item.translation}</div>
                  </React.Fragment>
                ))}
              </div>
            </div>
          </div>
        </div>
        
        {loading && <SpinnerOverlay />}
      </div>
    );
  };