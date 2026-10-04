"use client";

import React, {useState, useRef, useEffect} from 'react';
import Navbar from '@/components/Navbar/Navbar';
import SpinnerOverlay from '@/components/Spinner/SpinnerOverlay';
import FeedbackView from '@/components/Feedback/FeedbackView';

import { useRouter } from 'next/navigation';
import { useTranslations } from 'next-intl';
import { CourseViewModel } from '@/utils/Models/models';
import { GetCourses, DeleteCourseById } from '@/utils/Controllers/CourseController'
import { isCourseStillGenerating } from '@/utils/Course/courseGeneration'

import './page.css';

function getCourseStatus(course: CourseViewModel): 'Ready' | 'InProgress' | 'Failed' {
  if (course.status === 'Ready' || course.status === 'InProgress' || course.status === 'Failed')
    return course.status;

  if (course.hasModules)
    return 'Ready';

  if (course.createdAt) {
    const createdAtMs = Date.parse(course.createdAt);
    if (!Number.isNaN(createdAtMs) && Date.now() - createdAtMs >= 10 * 60 * 60 * 1000)
      return 'Failed';
  }

  if (course.hasModules === false)
    return 'InProgress';

  return 'Ready';
}

const PAGE_SIZE = 5;

export default function CourseList() {
  const t = useTranslations();
    const feedbackViewRef = useRef<any>(null); 
  const lastCourseRef = useRef<HTMLDivElement | null>(null);
  const loadingMoreRef = useRef(false);
  const coursesRef = useRef<CourseViewModel[]>([]);
  const [loading, setLoading] = useState(true);
  const [loadingMore, setLoadingMore] = useState(false);
  const [courses, setCourses] = useState<CourseViewModel[]>([]);
  const [hasMore, setHasMore] = useState(false);
  const [fbTitle, setfbhTitle] = useState('');
  const [fbBody, setfbhBody] = useState('');
  const [onFeedBackViewClick, setOnFeedBackViewClick] = useState<(() => void) | undefined>(undefined);

  const router = useRouter();
  coursesRef.current = courses;

  const showFeedback = (title: string, body:string, onClick?: Function) => {
      if (feedbackViewRef.current) {

          setfbhTitle(title);
          setfbhBody(body);
          setOnFeedBackViewClick(() => onClick); 

          feedbackViewRef.current.open();
      }
  };

  const loadCourses = async (showSpinner = false) => {
    if (showSpinner) setLoading(true);

    try {
      const targetCount = Math.max(coursesRef.current.length, PAGE_SIZE);
      let loaded: CourseViewModel[] = [];
      let pageHasMore = true;

      while (loaded.length < targetCount && pageHasMore) {
        const take = Math.min(50, targetCount - loaded.length);
        const page = await GetCourses(loaded.length, take);

        if (!page.courses.length) {
          pageHasMore = false;
          break;
        }

        loaded = loaded.concat(page.courses);
        pageHasMore = page.hasMore;
      }

      setCourses(loaded);
      setHasMore(pageHasMore);
    } finally {
      if (showSpinner) setLoading(false);
    }
  };

  const loadMoreCourses = () => {
    if (loadingMoreRef.current || !hasMore) return;

    loadingMoreRef.current = true;
    setLoadingMore(true);

    GetCourses(coursesRef.current.length, PAGE_SIZE)
      .then((page) => {
        setCourses((current) => {
          const existingIds = new Set(current.map((course) => course.id));
          const nextCourses = page.courses.filter((course) => !existingIds.has(course.id));
          return [...current, ...nextCourses];
        });
        setHasMore(page.hasMore);
      })
      .finally(() => {
        loadingMoreRef.current = false;
        setLoadingMore(false);
      });
  };

  let hasFetchedData = false;
  useEffect(() => {

      if(hasFetchedData == false){
        hasFetchedData = true;
        loadCourses(true);
      }
    
  }, []);

  useEffect(() => {
    if (!hasMore || loadingMore) return;

    const lastCourseElement = lastCourseRef.current;
    if (!lastCourseElement) return;

    const observer = new IntersectionObserver(
      (entries) => {
        if (entries[0]?.isIntersecting)
          loadMoreCourses();
      },
      { root: null, rootMargin: '0px', threshold: 0.1 }
    );

    observer.observe(lastCourseElement);

    return () => observer.disconnect();
  }, [hasMore, loadingMore, courses.length]);

  const hasGeneratingCourses = courses.some(course => isCourseStillGenerating(course));

  useEffect(() => {
    if (!hasGeneratingCourses) return;

    const intervalId = window.setInterval(() => {
      loadCourses(false);
    }, 4000);

    return () => window.clearInterval(intervalId);
  }, [hasGeneratingCourses]);

  useEffect(() => {
    const refreshOnFocus = () => loadCourses(false);
    const onVisibilityChange = () => {
      if (document.visibilityState === 'visible')
        refreshOnFocus();
    };

    window.addEventListener('focus', refreshOnFocus);
    document.addEventListener('visibilitychange', onVisibilityChange);

    return () => {
      window.removeEventListener('focus', refreshOnFocus);
      document.removeEventListener('visibilitychange', onVisibilityChange);
    };
  }, []);
  
  const DeleteCourse = async (id: string) => {
      setLoading(true);

      DeleteCourseById(id)
      .then((hasBeenDeleted: boolean) => {

        if(hasBeenDeleted)
          setCourses(courses.filter(c => c.id != id));
        
        if(hasBeenDeleted == false)
          showFeedback(t('common.error'), t('courses.tryAgain'));

      }).catch(() => showFeedback(t('common.error'), t('courses.listError')))
      .finally(() => setLoading(false));

  };

  const navigateToModule = async (course: CourseViewModel) => {
    if (getCourseStatus(course) !== 'Ready') return;

    localStorage.setItem("SelectedCourse", (course.text || '').substring(0, 300));
    router.push(`/Course/ModuleNavigator/${course.id}`);
  }

  const renderCourseAction = (course: CourseViewModel) => {
    const status = getCourseStatus(course);

    if (status === 'InProgress')
      return <span className="status-in-progress">{t('courses.inProgress')}</span>;

    if (status === 'Failed')
      return <span className="status-failed">{t('courses.failed')}</span>;

    return (
      <button className="course-start-btn" onClick={() => navigateToModule(course)}>
        {t('courses.start')}
      </button>
    );
  };

  return (
    <div>
      <Navbar/> 
      <div className="course-list-page">
        <div className="course-list-inner">
          <h1 className="course-list-title mainTxt">{t('courses.available')}</h1>
          <div className="course-list-items">
            {courses.map((course, index) => (
              <div
                key={course.id}
                className="course-card-item"
                ref={index === courses.length - 1 ? lastCourseRef : null}
              >
                <button className="course-archive-btn" onClick={() => DeleteCourse(course.id)}>
                  {t('courses.archive')}
                </button>
                <h3 className="course-card-title">{course.title}</h3>
                <p className="course-card-text">{(course.text || '').substring(0, 300)}</p>
                {renderCourseAction(course)}
              </div>
            ))}
          </div>
        </div>
      </div>
      {loading && <SpinnerOverlay />}      
      <FeedbackView ref={feedbackViewRef} title={fbTitle} body={fbBody} onClick={onFeedBackViewClick} />
    </div>
  );
}
