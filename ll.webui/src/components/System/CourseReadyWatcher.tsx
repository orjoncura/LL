'use client';

import { useEffect, useRef } from 'react';
import { GetCourses } from '@/utils/Controllers/CourseController';
import { CourseViewModel } from '@/utils/Models/models';
import { SendLocalNotifications } from '@/utils/System/Notification';
import { useToast } from '@/components/Toast/Toast';
import {
  COURSE_GENERATION_STARTED_EVENT,
  COURSE_WATCH_REQUESTED_EVENT,
  firstExerciseReadyMessage,
  isCourseStillGenerating,
  publishCoursesUpdated,
  readCourseIds,
  writeCourseIds,
} from '@/utils/Course/courseGeneration';

const pollIntervalMs = 4000;
const generationGraceMs = 20000;

export default function CourseReadyWatcher() {
  const { showToast, ToastContainer } = useToast();
  const showToastRef = useRef(showToast);
  showToastRef.current = showToast;

  useEffect(() => {
    let cancelled = false;
    let intervalId = 0;
    let graceUntil = 0;

    const stopPolling = () => {
      if (intervalId) {
        window.clearInterval(intervalId);
        intervalId = 0;
      }
    };

    const ensurePolling = () => {
      if (intervalId)
        return;

      intervalId = window.setInterval(() => {
        void tick();
      }, pollIntervalMs);
    };

    const announce = (course: CourseViewModel) => {
      const announced = readCourseIds('announced');
      if (announced.has(course.id))
        return;

      const message = firstExerciseReadyMessage(course.title);
      const pending = readCourseIds('pending');

      if (document.visibilityState === 'visible') {
        showToastRef.current(message);
        announced.add(course.id);
        pending.delete(course.id);
        writeCourseIds('announced', announced);
        writeCourseIds('pending', pending);
        return;
      }

      if (typeof Notification !== 'undefined' && Notification.permission === 'granted') {
        void SendLocalNotifications('Your first exercise is ready', message, true);
        announced.add(course.id);
        pending.delete(course.id);
        writeCourseIds('announced', announced);
        writeCourseIds('pending', pending);
        return;
      }

      pending.add(course.id);
      writeCourseIds('pending', pending);
    };

    const flushPendingToasts = (courses: CourseViewModel[]) => {
      if (document.visibilityState !== 'visible')
        return;

      const pending = readCourseIds('pending');
      if (pending.size === 0)
        return;

      const announced = readCourseIds('announced');
      for (const course of courses) {
        if (!pending.has(course.id) || announced.has(course.id) || !course.hasModules)
          continue;

        showToastRef.current(firstExerciseReadyMessage(course.title));
        announced.add(course.id);
        pending.delete(course.id);
      }

      writeCourseIds('announced', announced);
      writeCourseIds('pending', pending);
    };

    const tick = async () => {
      let courses: CourseViewModel[] = [];
      try {
        const page = await GetCourses(0, 50);
        courses = page.courses;
      } catch {
        return;
      }

      if (cancelled || courses == null)
        return;

      publishCoursesUpdated(courses);

      const seenWithoutModules = readCourseIds('seen');

      for (const course of courses) {
        if (!course.hasModules) {
          if (isCourseStillGenerating(course))
            seenWithoutModules.add(course.id);
          else
            seenWithoutModules.delete(course.id);

          continue;
        }

        const createdAtMs = course.createdAt ? Date.parse(course.createdAt) : Number.NaN;
        const createdDuringThisWait = Date.now() < graceUntil
          && !Number.isNaN(createdAtMs)
          && Date.now() - createdAtMs < generationGraceMs + 5000;
        const watchedWhileEmpty = seenWithoutModules.has(course.id);

        if (watchedWhileEmpty || createdDuringThisWait)
          announce(course);

        seenWithoutModules.delete(course.id);
      }

      writeCourseIds('seen', seenWithoutModules);
      flushPendingToasts(courses);

      // Only keep polling until first modules appear (toast job). Full module
      // generation is tracked on ModuleNavigator via isCompleted.
      const waitingForFirstModules = courses.some(
        (course) => !course.hasModules && isCourseStillGenerating(course)
      );
      if (waitingForFirstModules || Date.now() < graceUntil)
        ensurePolling();
      else
        stopPolling();
    };

    const onGenerationStarted = () => {
      graceUntil = Date.now() + generationGraceMs;
      ensurePolling();
      void tick();
    };

    const onWatchRequested = () => {
      ensurePolling();
      void tick();
    };

    const onVisibilityChange = () => {
      if (document.visibilityState !== 'visible')
        return;

      // Only refresh when we already have a reason to watch.
      if (intervalId || readCourseIds('pending').size > 0 || readCourseIds('seen').size > 0)
        void tick();
    };

    window.addEventListener(COURSE_GENERATION_STARTED_EVENT, onGenerationStarted);
    window.addEventListener(COURSE_WATCH_REQUESTED_EVENT, onWatchRequested);
    document.addEventListener('visibilitychange', onVisibilityChange);

    if (readCourseIds('pending').size > 0 || readCourseIds('seen').size > 0)
      void tick();

    return () => {
      cancelled = true;
      stopPolling();
      window.removeEventListener(COURSE_GENERATION_STARTED_EVENT, onGenerationStarted);
      window.removeEventListener(COURSE_WATCH_REQUESTED_EVENT, onWatchRequested);
      document.removeEventListener('visibilitychange', onVisibilityChange);
    };
  }, []);

  return <ToastContainer />;
}
