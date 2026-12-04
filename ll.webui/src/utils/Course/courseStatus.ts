import { CourseViewModel } from '@/utils/Models/models';

export function getCourseStatus(course: CourseViewModel): 'Ready' | 'InProgress' | 'Failed' {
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
