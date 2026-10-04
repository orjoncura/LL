import { CourseViewModel } from '@/utils/Models/models';

const failureWindowMs = 10 * 60 * 60 * 1000;

export const COURSE_GENERATION_STARTED_EVENT = 'll-course-generation-started';
export const COURSE_WATCH_REQUESTED_EVENT = 'll-course-watch-requested';
export const COURSES_UPDATED_EVENT = 'll-courses-updated';

const announcedKey = 'll-course-ready-announced';
const seenWithoutModulesKey = 'll-course-seen-without-modules';
const pendingToastKey = 'll-course-ready-pending-toast';

export function signalCourseGenerationStarted() {
  window.dispatchEvent(new Event(COURSE_GENERATION_STARTED_EVENT));
}

export function requestCourseWatch() {
  window.dispatchEvent(new Event(COURSE_WATCH_REQUESTED_EVENT));
}

export function publishCoursesUpdated(courses: CourseViewModel[]) {
  window.dispatchEvent(new CustomEvent(COURSES_UPDATED_EVENT, { detail: { courses } }));
}

export function isCourseStillGenerating(course: CourseViewModel): boolean {
  if (course.isCompleted || course.status === 'Failed')
    return false;

  if (course.createdAt) {
    const createdAtMs = Date.parse(course.createdAt);
    if (!Number.isNaN(createdAtMs) && Date.now() - createdAtMs >= failureWindowMs)
      return false;
  }

  return true;
}

export function firstExerciseReadyMessage(title: string): string {
  const name = title.trim() || 'your course';
  return `Key Words for ${name} are ready. You can start while the rest are prepared.`;
}

export function readCourseIds(key: 'announced' | 'seen' | 'pending'): Set<string> {
  const storageKey = key === 'announced'
    ? announcedKey
    : key === 'seen'
      ? seenWithoutModulesKey
      : pendingToastKey;

  try {
    const raw = sessionStorage.getItem(storageKey);
    if (!raw)
      return new Set();

    const parsed = JSON.parse(raw);
    return new Set(Array.isArray(parsed) ? parsed.filter((id) => typeof id === 'string') : []);
  } catch {
    return new Set();
  }
}

export function writeCourseIds(key: 'announced' | 'seen' | 'pending', ids: Set<string>) {
  const storageKey = key === 'announced'
    ? announcedKey
    : key === 'seen'
      ? seenWithoutModulesKey
      : pendingToastKey;

  sessionStorage.setItem(storageKey, JSON.stringify([...ids]));
}
