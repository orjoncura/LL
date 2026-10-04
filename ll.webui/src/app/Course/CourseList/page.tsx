"use client";

import React, {useState, useRef, useEffect} from 'react';
import Navbar from '@/components/Navbar/Navbar';
import SpinnerOverlay from '@/components/Spinner/SpinnerOverlay';
import FeedbackView from '@/components/Feedback/FeedbackView';

import { useRouter } from 'next/navigation';
import { useTranslations } from 'next-intl';
import { CourseViewModel } from '@/utils/Models/models';
import { GetCourses, DeleteCourseById } from '@/utils/Controllers/CourseController'
import {
  COURSES_UPDATED_EVENT,
  isCourseStillGenerating,
  requestCourseWatch,
} from '@/utils/Course/courseGeneration'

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
  const searchRef = useRef('');
  const [loading, setLoading] = useState(true);
  const [loadingMore, setLoadingMore] = useState(false);
  const [courses, setCourses] = useState<CourseViewModel[]>([]);
  const [hasMore, setHasMore] = useState(false);
  const [search, setSearch] = useState('');
  const [fbTitle, setfbhTitle] = useState('');
  const [fbBody, setfbhBody] = useState('');
  const [onFeedBackViewClick, setOnFeedBackViewClick] = useState<(() => void) | undefined>(undefined);

  const router = useRouter();
  coursesRef.current = courses;
  searchRef.current = search;

  const showFeedback = (title: string, body:string, onClick?: Function) => {
      if (feedbackViewRef.current) {

          setfbhTitle(title);
          setfbhBody(body);
          setOnFeedBackViewClick(() => onClick); 

          feedbackViewRef.current.open();
      }
  };

  const loadMoreCourses = () => {
    if (loadingMoreRef.current || !hasMore) return;

    loadingMoreRef.current = true;
    setLoadingMore(true);

    const searchTerm = searchRef.current;
    GetCourses(coursesRef.current.length, PAGE_SIZE, searchTerm)
      .then((page) => {
        if (searchRef.current !== searchTerm) return;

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

  useEffect(() => {
    let cancelled = false;
    const showSpinner = coursesRef.current.length === 0;

    if (showSpinner)
      setLoading(true);

    loadingMoreRef.current = false;
    setLoadingMore(false);
    setHasMore(false);

    GetCourses(0, PAGE_SIZE, search)
      .then((page) => {
        if (cancelled) return;
        setCourses(page.courses);
        setHasMore(page.hasMore);

        // Ask the global watcher to poll only when something is still generating.
        if (page.courses.some((course) => !course.hasModules && isCourseStillGenerating(course)))
          requestCourseWatch();
      })
      .finally(() => {
        if (!cancelled) setLoading(false);
      });

    return () => {
      cancelled = true;
    };
  }, [search]);

  useEffect(() => {
    const onCoursesUpdated = (event: Event) => {
      const detail = (event as CustomEvent<{ courses?: CourseViewModel[] }>).detail;
      const updated = detail?.courses;
      if (!updated?.length) return;

      setCourses((current) => {
        if (!current.length) return current;

        const byId = new Map(updated.map((course) => [course.id, course]));
        let changed = false;
        const next = current.map((course) => {
          const fresh = byId.get(course.id);
          if (!fresh) return course;
          if (
            fresh.status === course.status
            && fresh.hasModules === course.hasModules
            && fresh.isCompleted === course.isCompleted
            && fresh.title === course.title
          ) {
            return course;
          }
          changed = true;
          return { ...course, ...fresh };
        });

        return changed ? next : current;
      });
    };

    window.addEventListener(COURSES_UPDATED_EVENT, onCoursesUpdated);
    return () => window.removeEventListener(COURSES_UPDATED_EVENT, onCoursesUpdated);
  }, []);

  useEffect(() => {
    if (!hasMore || loadingMore || loading) return;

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
  }, [hasMore, loadingMore, loading, courses.length, search]);
  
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
          <input
            type="search"
            className="course-list-search mainTxt"
            placeholder={t('courses.search')}
            value={search}
            onChange={(event) => setSearch(event.target.value)}
            aria-label={t('courses.search')}
          />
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
