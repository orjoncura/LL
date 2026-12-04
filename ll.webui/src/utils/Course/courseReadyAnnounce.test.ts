import { describe, it, expect, beforeEach } from 'vitest';
import { collectPendingToastMessages, decideAnnounce } from './courseReadyAnnounce';
import { writeCourseIds } from './courseGeneration';
import { CourseViewModel } from '@/utils/Models/models';

function course(partial: Partial<CourseViewModel> = {}): CourseViewModel {
  return {
    id: 'course-1',
    title: 'Italian',
    text: '',
    isCompleted: false,
    hasModules: true,
    status: 'Ready',
    createdAt: new Date().toISOString(),
    createdDate: { minute: 0, day: 1, month: 1, asString: '' },
    ...partial,
  };
}

beforeEach(() => {
  sessionStorage.clear();
});

describe('decideAnnounce', () => {
  it('skips already announced courses', () => {
    writeCourseIds('announced', new Set(['course-1']));
    expect(decideAnnounce(course(), 'visible', 'granted')).toEqual({ action: 'skip' });
  });

  it('toasts when visible', () => {
    const result = decideAnnounce(course(), 'visible', 'denied');
    expect(result.action).toBe('toast');
    if (result.action === 'toast')
      expect(result.message).toContain('Italian');
  });

  it('notifies when hidden and permission granted', () => {
    const result = decideAnnounce(course(), 'hidden', 'granted');
    expect(result.action).toBe('notification');
  });

  it('queues pending when hidden without permission', () => {
    expect(decideAnnounce(course(), 'hidden', 'denied')).toEqual({ action: 'pending' });
  });
});

describe('collectPendingToastMessages', () => {
  it('returns nothing when not visible', () => {
    writeCourseIds('pending', new Set(['course-1']));
    expect(collectPendingToastMessages([course()], 'hidden')).toEqual([]);
  });

  it('flushes pending courses with modules', () => {
    writeCourseIds('pending', new Set(['course-1']));
    const messages = collectPendingToastMessages([course()], 'visible');
    expect(messages).toHaveLength(1);
    expect(messages[0]).toContain('Italian');
  });
});
