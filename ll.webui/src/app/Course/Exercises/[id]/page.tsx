"use client";

import { useEffect, useRef, useState } from "react";
import Navbar from '@/components/Navbar/Navbar';
import SpinnerOverlay from '@/components/Spinner/SpinnerOverlay';
import FeedbackView from '@/components/Feedback/FeedbackView';
import { GetExercisesByModuleId, MarkModuleAsComplete } from '@/utils/Controllers/CourseController';
import { ExerciseViewModel } from '@/utils/Models/models';
import { useParams, useRouter } from 'next/navigation';
import { useTranslations } from 'next-intl';
import './page.css';

type WordChip = { id: number; word: string };

function splitWords(text: string): string[] {
  return text.match(/[\p{L}\p{M}'’-]+/gu) ?? [];
}

function shuffle<T>(items: T[]): T[] {
  const copy = [...items];
  for (let i = copy.length - 1; i > 0; i--) {
    const j = Math.floor(Math.random() * (i + 1));
    [copy[i], copy[j]] = [copy[j], copy[i]];
  }
  return copy;
}

function buildBank(exercise: ExerciseViewModel): WordChip[] {
  const words = [
    ...splitWords(exercise.translated || ''),
    ...splitWords(exercise.extra || ''),
  ];

  return shuffle(words.map((word, id) => ({ id, word })));
}

export default function ExercisesPage() {
  const t = useTranslations();
  const feedbackViewRef = useRef<any>(null);
  const [exercises, setExercises] = useState<ExerciseViewModel[]>([]);
  const [index, setIndex] = useState(0);
  const [bank, setBank] = useState<WordChip[]>([]);
  const [answer, setAnswer] = useState<WordChip[]>([]);
  const [loading, setLoading] = useState(true);
  const [fbTitle, setfbhTitle] = useState('');
  const [fbBody, setfbhBody] = useState('');
  const [onFeedBackViewClick, setOnFeedBackViewClick] = useState<(() => void) | undefined>(undefined);
  const params = useParams<{ id: string }>();
  const router = useRouter();

  const showFeedback = (title: string, body: string, onClick?: Function) => {
    if (feedbackViewRef.current) {
      setfbhTitle(title);
      setfbhBody(body);
      setOnFeedBackViewClick(() => onClick);
      feedbackViewRef.current.open();
    }
  };

  useEffect(() => {
    let cancelled = false;
    setLoading(true);

    GetExercisesByModuleId(params.id)
      .then((items: ExerciseViewModel[]) => {
        if (cancelled || items == null)
          return;

        const ready = items.filter(item =>
          (item.original || '').trim().length > 0
          && (item.translated || '').trim().length > 0);

        setExercises(ready);
        if (ready.length > 0) {
          setBank(buildBank(ready[0]));
          setAnswer([]);
        }
      })
      .finally(() => {
        if (!cancelled)
          setLoading(false);
      });

    return () => {
      cancelled = true;
    };
  }, [params.id]);

  const current = exercises[index];
  const target = current ? splitWords(current.translated || '').join(' ').toLowerCase() : '';
  const built = answer.map(chip => chip.word).join(' ').toLowerCase();
  const isCorrect = target.length > 0 && built === target;

  const moveToAnswer = (chip: WordChip) => {
    setBank(currentBank => currentBank.filter(item => item.id !== chip.id));
    setAnswer(currentAnswer => [...currentAnswer, chip]);
  };

  const moveToBank = (chip: WordChip) => {
    setAnswer(currentAnswer => currentAnswer.filter(item => item.id !== chip.id));
    setBank(currentBank => [...currentBank, chip]);
  };

  const goToExercise = (nextIndex: number) => {
    const next = exercises[nextIndex];
    setIndex(nextIndex);
    setAnswer([]);
    setBank(next ? buildBank(next) : []);
  };

  const finish = () => {
    setLoading(true);
    MarkModuleAsComplete(params.id)
      .catch(() => showFeedback("Error", "Something went wrong - Please try again later."))
      .finally(() => {
        router.back();
        setLoading(false);
      });
  };

  const continueAfterCorrect = () => {
    if (!isCorrect)
      return;

    if (index < exercises.length - 1)
      goToExercise(index + 1);
    else
      finish();
  };

  return (
    <div>
      <Navbar />
      <div className="exercise-page">
        {current && (
          <>
            <h1 className="exercise-title">{current.original}</h1>
            <div className="exercise-rows">
              <div className="exercise-row">
                {answer.map((chip) => (
                  <button
                    key={`answer-${chip.id}`}
                    className="exercise-word-btn"
                    onClick={() => moveToBank(chip)}
                  >
                    {chip.word}
                  </button>
                ))}
              </div>
              <div className="exercise-row">
                {bank.map((chip) => (
                  <button
                    key={`bank-${chip.id}`}
                    className="exercise-word-btn"
                    onClick={() => moveToAnswer(chip)}
                  >
                    {chip.word}
                  </button>
                ))}
              </div>
            </div>
            <button
              className="custom-button"
              disabled={!isCorrect}
              onClick={continueAfterCorrect}
            >
              {index < exercises.length - 1 ? t('courses.next') : t('courses.finish')}
            </button>
          </>
        )}

        {!loading && exercises.length === 0 && (
          <h1 className="exercise-title">{t('courses.exercisesNotReady')}</h1>
        )}
      </div>
      <FeedbackView ref={feedbackViewRef} title={fbTitle} body={fbBody} onClick={onFeedBackViewClick} />
      {loading && <SpinnerOverlay />}
    </div>
  );
}
