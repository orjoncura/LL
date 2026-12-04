import { describe, it, expect, vi, afterEach, beforeEach } from 'vitest';
import {
  COURSE_GENERATION_STARTED_EVENT,
  COURSES_UPDATED_EVENT,
  firstExerciseReadyMessage,
  isCourseStillGenerating,
  publishCoursesUpdated,
  readCourseIds,
  requestCourseWatch,
  signalCourseGenerationStarted,
  writeCourseIds,
  COURSE_WATCH_REQUESTED_EVENT,
} from './courseGeneration';
import { CourseViewModel } from '@/utils/Models/models';

function course(partial: Partial<CourseViewModel>): CourseViewModel {
  return {
    id: 'c1',
    title: 'Spanish',
    text: '',
    isCompleted: false,
    hasModules: false,
    status: 'InProgress',
    createdAt: new Date().toISOString(),
    createdDate: { minute: 0, day: 1, month: 1, asString: '' },
    ...partial,
  };
}

afterEach(() => {
  vi.useRealTimers();
  sessionStorage.clear();
});

describe('isCourseStillGenerating', () => {
  it('returns false when completed or failed', () => {
    expect(isCourseStillGenerating(course({ isCompleted: true }))).toBe(false);
    expect(isCourseStillGenerating(course({ status: 'Failed' }))).toBe(false);
  });

  it('returns false after the failure window', () => {
    vi.useFakeTimers();
    vi.setSystemTime(new Date('2026-01-02T12:00:00Z'));
    expect(
      isCourseStillGenerating(course({ createdAt: '2026-01-01T01:00:00Z', status: 'InProgress' }))
    ).toBe(false);
  });

  it('returns true while still generating', () => {
    expect(isCourseStillGenerating(course({ status: 'InProgress' }))).toBe(true);
  });
});

describe('firstExerciseReadyMessage', () => {
  it('uses the title or a fallback', () => {
    expect(firstExerciseReadyMessage('Spanish Basics')).toContain('Spanish Basics');
    expect(firstExerciseReadyMessage('   ')).toContain('your course');
  });
});

describe('readCourseIds / writeCourseIds', () => {
  it('round-trips ids through sessionStorage', () => {
    writeCourseIds('announced', new Set(['a', 'b']));
    expect([...readCourseIds('announced')].sort()).toEqual(['a', 'b']);
  });

  it('returns empty set for invalid storage', () => {
    sessionStorage.setItem('ll-course-ready-announced', '{bad');
    expect(readCourseIds('announced').size).toBe(0);
  });
});

describe('events', () => {
  beforeEach(() => {
    sessionStorage.clear();
  });

  it('dispatches generation and watch events', () => {
    const started = vi.fn();
    const watch = vi.fn();
    window.addEventListener(COURSE_GENERATION_STARTED_EVENT, started);
    window.addEventListener(COURSE_WATCH_REQUESTED_EVENT, watch);

    signalCourseGenerationStarted();
    requestCourseWatch();

    expect(started).toHaveBeenCalledTimes(1);
    expect(watch).toHaveBeenCalledTimes(1);

    window.removeEventListener(COURSE_GENERATION_STARTED_EVENT, started);
    window.removeEventListener(COURSE_WATCH_REQUESTED_EVENT, watch);
  });

  it('publishes courses updated with detail', () => {
    const handler = vi.fn();
    window.addEventListener(COURSES_UPDATED_EVENT, handler as EventListener);
    const items = [course({ id: 'x' })];
    publishCoursesUpdated(items);
    expect(handler).toHaveBeenCalledTimes(1);
    expect((handler.mock.calls[0][0] as CustomEvent).detail.courses).toEqual(items);
    window.removeEventListener(COURSES_UPDATED_EVENT, handler as EventListener);
  });
});
