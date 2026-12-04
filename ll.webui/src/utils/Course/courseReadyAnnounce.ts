import { CourseViewModel } from '@/utils/Models/models';
import {
  firstExerciseReadyMessage,
  readCourseIds,
  writeCourseIds,
} from '@/utils/Course/courseGeneration';

export type AnnounceResult =
  | { action: 'toast'; message: string }
  | { action: 'notification'; message: string }
  | { action: 'pending' }
  | { action: 'skip' };

export function decideAnnounce(
  course: CourseViewModel,
  visibilityState: DocumentVisibilityState,
  notificationPermission: NotificationPermission | 'unsupported'
): AnnounceResult {
  const announced = readCourseIds('announced');
  if (announced.has(course.id))
    return { action: 'skip' };

  const message = firstExerciseReadyMessage(course.title);
  const pending = readCourseIds('pending');

  if (visibilityState === 'visible') {
    announced.add(course.id);
    pending.delete(course.id);
    writeCourseIds('announced', announced);
    writeCourseIds('pending', pending);
    return { action: 'toast', message };
  }

  if (notificationPermission === 'granted') {
    announced.add(course.id);
    pending.delete(course.id);
    writeCourseIds('announced', announced);
    writeCourseIds('pending', pending);
    return { action: 'notification', message };
  }

  pending.add(course.id);
  writeCourseIds('pending', pending);
  return { action: 'pending' };
}

export function collectPendingToastMessages(
  courses: CourseViewModel[],
  visibilityState: DocumentVisibilityState
): string[] {
  if (visibilityState !== 'visible')
    return [];

  const pending = readCourseIds('pending');
  if (pending.size === 0)
    return [];

  const announced = readCourseIds('announced');
  const messages: string[] = [];

  for (const course of courses) {
    if (!pending.has(course.id) || announced.has(course.id) || !course.hasModules)
      continue;

    messages.push(firstExerciseReadyMessage(course.title));
    announced.add(course.id);
    pending.delete(course.id);
  }

  writeCourseIds('announced', announced);
  writeCourseIds('pending', pending);
  return messages;
}
