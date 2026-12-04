import { describe, it, expect, vi, afterEach } from 'vitest';
import { getCourseStatus } from './courseStatus';
import { CourseViewModel } from '@/utils/Models/models';

function course(partial: Partial<CourseViewModel>): CourseViewModel {
  return {
    id: '1',
    title: 'Course',
    text: 'text',
    isCompleted: false,
    hasModules: false,
    status: '',
    createdAt: new Date().toISOString(),
    createdDate: { minute: 0, day: 1, month: 1, asString: '' },
    ...partial,
  };
}

afterEach(() => {
  vi.useRealTimers();
});

describe('getCourseStatus', () => {
  it('returns explicit status when present', () => {
    expect(getCourseStatus(course({ status: 'Failed' }))).toBe('Failed');
    expect(getCourseStatus(course({ status: 'Ready' }))).toBe('Ready');
    expect(getCourseStatus(course({ status: 'InProgress' }))).toBe('InProgress');
  });

  it('returns Ready when modules exist', () => {
    expect(getCourseStatus(course({ hasModules: true, status: 'Unknown' }))).toBe('Ready');
  });

  it('returns Failed after the 10 hour window without modules', () => {
    vi.useFakeTimers();
    vi.setSystemTime(new Date('2026-01-02T12:00:00Z'));
    expect(
      getCourseStatus(
        course({
          hasModules: false,
          status: 'Unknown',
          createdAt: '2026-01-01T01:00:00Z',
        })
      )
    ).toBe('Failed');
  });

  it('returns InProgress while waiting for modules', () => {
    expect(
      getCourseStatus(
        course({
          hasModules: false,
          status: 'Unknown',
          createdAt: new Date().toISOString(),
        })
      )
    ).toBe('InProgress');
  });
});
