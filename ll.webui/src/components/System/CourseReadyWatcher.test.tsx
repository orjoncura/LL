import { describe, it, expect, vi, beforeEach } from 'vitest';
import { render, waitFor, screen } from '@testing-library/react';
import CourseReadyWatcher from './CourseReadyWatcher';
import {
  COURSE_GENERATION_STARTED_EVENT,
  writeCourseIds,
} from '@/utils/Course/courseGeneration';

const getCourses = vi.fn();
const sendLocalNotifications = vi.fn();

vi.mock('@/utils/Controllers/CourseController', () => ({
  GetCourses: (...args: unknown[]) => getCourses(...args),
}));

vi.mock('@/utils/System/Notification', () => ({
  SendLocalNotifications: (...args: unknown[]) => sendLocalNotifications(...args),
}));

describe('CourseReadyWatcher', () => {
  beforeEach(() => {
    sessionStorage.clear();
    getCourses.mockReset();
    sendLocalNotifications.mockReset();
  });

  it('announces newly ready courses after generation starts', async () => {
    getCourses.mockResolvedValue({
      courses: [
        {
          id: 'c1',
          title: 'German',
          text: '',
          isCompleted: false,
          hasModules: true,
          status: 'Ready',
          createdAt: new Date().toISOString(),
          createdDate: { minute: 0, day: 1, month: 1, asString: '' },
        },
      ],
      totalCount: 1,
      hasMore: false,
    });

    writeCourseIds('seen', new Set(['c1']));
    render(<CourseReadyWatcher />);
    window.dispatchEvent(new Event(COURSE_GENERATION_STARTED_EVENT));

    await waitFor(() => {
      expect(getCourses).toHaveBeenCalled();
      expect(screen.getByText(/Key Words for German are ready/)).toBeInTheDocument();
    });
  });
});
