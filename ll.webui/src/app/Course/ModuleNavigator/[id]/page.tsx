"use client";

import { useState, useEffect } from "react";
import { GetCourseById, GetModulesByCourseId } from '@/utils/Controllers/CourseController'
import { isCourseStillGenerating } from '@/utils/Course/courseGeneration'
import { ModuleViewModel} from '@/utils/Models/models';
import { useParams } from 'next/navigation'
import { useRouter } from 'next/navigation';
import { useTranslations } from 'next-intl';
import { CheckCircle2, Circle, Play, BookOpen, Dumbbell, ChevronRight } from 'lucide-react';

import SpinnerOverlay from '@/components/Spinner/SpinnerOverlay';
import Navbar from '@/components/Navbar/Navbar';

import './page.css';


export default function ModuleNavigator() {
  const t = useTranslations();
  const [modules, setModules] = useState<ModuleViewModel[]>([]);
  const [loading, setLoading] = useState(false);
  const [stillPreparing, setStillPreparing] = useState(false);
  const params = useParams<{ id: string; }>()
  const router = useRouter();
  const completedCount = modules.filter(m => m.completed).length;
  const totalCount = modules.length;
  const progressPercentage = totalCount === 0 ? 0 : (completedCount / totalCount) * 100;
  const nextModule = modules.find(m => !m.completed);

  useEffect(() => {
    let cancelled = false;
    let intervalId = 0;

    const stopPolling = () => {
      if (intervalId) {
        window.clearInterval(intervalId);
        intervalId = 0;
      }
    };

    const loadModules = (showSpinner: boolean) => {
      if (showSpinner)
        setLoading(true);

      Promise.all([
        GetModulesByCourseId(params.id),
        GetCourseById(params.id),
      ])
        .then(([moduleViewModel, course]) => {
          if (cancelled)
            return;

          if (!course) {
            setStillPreparing(false);
            stopPolling();
          } else {
            const generating = isCourseStillGenerating(course);
            setStillPreparing(generating);
            if (!generating)
              stopPolling();
          }

          if (moduleViewModel != null) {
            setModules(current => {
              if (moduleViewModel.length === 0 && current.length > 0)
                return current;

              return moduleViewModel;
            });
          }
        })
        .finally(() => {
          if (!cancelled && showSpinner)
            setLoading(false);
        });
    };

    loadModules(true);
    intervalId = window.setInterval(() => loadModules(false), 4000);

    return () => {
      cancelled = true;
      stopPolling();
    };
  }, [params.id]);

  const navigateToModule = async (mod: ModuleViewModel) => {
      
    if(mod.typeId == 1)
      router.push(`/Course/Flashcards/${mod.id}`)

    if(mod.typeId == 2)
      router.push(`/Course/Exercises/${mod.id}`)

    if(mod.typeId == 3)
      router.push(`/Course/Multiselect/${mod.id}`)
  };


  return (
    <div>
      <Navbar/> 
      <div className="app-container">
        <div className="app-content">
          {/* Header */}
          <div className="header">
            <h1 className="title">{t('courses.learningPath')}</h1>
            <p className="subtitle">{t('courses.learningSubtitle')}</p>
            {stillPreparing && (
              <p className="preparing-note">{t('courses.preparing')}</p>
            )}

            {/* Progress Overview */}
            <div className="progress-card">
              <div className="progress-header">
                <span className="progress-label">{t('courses.inProgressLabel')}</span>
              </div>
              <div className="progress-bar-container">
                <div
                  className="progress-bar-fill"
                  style={{ width: `${progressPercentage}%` }}
                />
              </div>
            </div>
          </div>

          {/* Module List */}
          <div className="module-list">
            {modules.map((module) => {
              const Icon = module.typeId == 1 ? BookOpen : Dumbbell;

              return (
                <div
                  key={module.id}
                  className={`module-card ${module.completed ? 'completed' : 'incomplete'}`}
                >
                  <div className="module-content">
                    {/* Status Icon */}
                    <div className={`status-icon ${module.completed ? 'completed' : 'incomplete'}`}>
                      {module.completed ? (
                        <CheckCircle2 size={24} color="white" />
                      ) : (
                        <Circle size={24} color="#9ca3af" />
                      )}
                    </div>

                    {/* Content */}
                    <div className="module-info">
                      <div className="module-title-row">
                        <Icon size={16} color={module.completed ? 'var(--color-primary)' : 'var(--color-text-disabled)'} />
                        <h3 className={`module-title ${module.completed ? 'completed' : 'incomplete'}`}>
                          {module.title}
                        </h3>
                      </div>
                      <p className="module-status">
                        {module.completed ? t('courses.moduleCompleted') : t('courses.notStarted')}
                      </p>
                    </div>

                    {/* Action Button */}
                    <button
                      onClick={() => navigateToModule(module)}
                      disabled={module.completed}
                      className={`action-button ${module.completed ? 'completed' : 'incomplete'}`}
                    >
                      {module.completed ? (
                        <>
                          <CheckCircle2 size={16} />
                          {t('courses.done')}
                        </>
                      ) : (
                        <>
                          <Play size={16} />
                          {t('courses.start')}
                        </>
                      )}
                    </button>
                  </div>

                  {/* Completion indicator line */}
                  {module.completed && <div className="completion-line" />}
                </div>
              );
            })}
          </div>

          {/* Next Step Suggestion */}
          {completedCount < totalCount && nextModule && (
            <div className="continue-card">
              <div className="continue-content">
                <div>
                  <h3 className="continue-title">{t('courses.continueLearning')}</h3>
                  <p className="continue-subtitle">
                    {nextModule.typeId === 1 ? t('courses.flashcards') : t('courses.exercises')}: {nextModule.title}
                  </p>
                </div>
                <button
                  onClick={() => navigateToModule(nextModule)}
                  className="continue-button"
                >
                  {t('courses.continue')}
                  <ChevronRight size={16} />
                </button>
              </div>
            </div>
          )}

          {/* Completion Message */}
          {totalCount > 0 && completedCount === totalCount && (
            <div className="completion-card">
              <div className="completion-icon">
                <CheckCircle2 size={40} />
              </div>
              <h3 className="completion-title">{t('courses.congratulations')}</h3>
              <p className="completion-message">{t('courses.completed')}</p>
            </div>
          )}
        </div>
      </div>

        {loading && <SpinnerOverlay />}
    </div>
  );
}
