import { GET, POST, PUT, PATCH, DELETE, CreateAudio } from '@/utils/Security/httpClient'

import 
{
   WordViewModel, 
   CourseRequestModel, 
   CourseViewModel,
   CoursesPageViewModel,
   ExerciseViewModel,
   SentenceGroupsResponse,
   CreatedModuleViewModel,
   CreateModulesRequest,
   ModuleViewModel, 
   DeleteCourseWordModel,
   SetWordDifficultyModel, 
   GetWordsByDifficultyModel 
} from '@/utils/Models/models';

export async function GetKeyWords(languageId: number): Promise<WordViewModel[]> {
  const response = await GET<WordViewModel[]>('/Course/GetKeyWords?languageId=' +  languageId);

  if (!response || response.length === 0) {
    return [];
  }

  return response;
}

export async function Create(courseRequestModel: CourseRequestModel): Promise<string | null> {
    const courseId = await POST<string>('/Course/Create', JSON.stringify(courseRequestModel));
    return typeof courseId === 'string' && courseId.length > 0 ? courseId : null;
}

export async function GetSentenceGroups(courseId: string): Promise<SentenceGroupsResponse | null> {
    const response = await GET<SentenceGroupsResponse>('/Course/GetSentenceGroups?courseId=' + encodeURIComponent(courseId));
    if (!response)
        return null;

    return response;
}

export async function CreateModules(request: CreateModulesRequest): Promise<CreatedModuleViewModel[] | null> {
    const response = await POST<CreatedModuleViewModel[]>('/Course/CreateModules', JSON.stringify(request));
    if (!response)
        return null;

    return response;
}

const coursesInFlight = new Map<string, Promise<CoursesPageViewModel>>();

export async function GetCourses(skip = 0, take = 5, search = ''): Promise<CoursesPageViewModel> {
  const trimmedSearch = search.trim();
  const key = `${skip}:${take}:${trimmedSearch}`;
  const existing = coursesInFlight.get(key);
  if (existing)
    return existing;

  const request = (async () => {
    try {
      const params = new URLSearchParams({
        skip: String(skip),
        take: String(take),
      });
      if (trimmedSearch)
        params.set('search', trimmedSearch);

      const response = await GET<CoursesPageViewModel>(`/Course/GetCourses?${params.toString()}`);

      if (!response || !Array.isArray(response.courses)) {
        return { courses: [], totalCount: 0, hasMore: false };
      }

      return response;
    } finally {
      coursesInFlight.delete(key);
    }
  })();

  coursesInFlight.set(key, request);
  return request;
}

export async function GetCourseById(courseId: string): Promise<CourseViewModel | null> {
  const response = await GET<CourseViewModel>('/Course/GetCourseById?courseId=' + courseId);

  if (!response)
    return null;

  return response;
}

export async function DeleteCourseById(courseId: string): Promise<boolean> {
  return await DELETE<boolean>('/Course/DeleteCourseById?courseId=' +  courseId);
}

export async function GetExercisesByModuleId(moduleId: string): Promise<ExerciseViewModel[]> {
  const response = await GET<ExerciseViewModel[]>('/Course/GetExercisesByModuleId?moduleId=' + moduleId);

  if (!response || response.length === 0) {
    return [];
  }

  return response;
}

export async function MarkModuleAsComplete(moduleId: string): Promise<boolean> {
  return await PATCH<boolean>('/Course/MarkModuleAsComplete?moduleId=' + moduleId);
}

export async function GetCourseWords(moduleId: string): Promise<WordViewModel[]> {
  const response = await GET<WordViewModel[]>('/Course/GetCourseWords?moduleId=' + moduleId);

  if (!response || response.length === 0) {
    return [];
  }

  return response;
}

export async function GetModulesByCourseId(moduleId: string): Promise<ModuleViewModel[]> {
  const response = await GET<ModuleViewModel[]>('/Course/GetModulesByCourseId?courseId=' + moduleId);

  if (!response || response.length === 0) {
    return [];
  }

  return response;
}
export async function DeleteCourseWord(moduleId: string, wordId: string): Promise<boolean> {

    const data: DeleteCourseWordModel = { "moduleId": moduleId, "wordId": wordId };

    return await DELETE<boolean>('/Course/DeleteCourseWord', JSON.stringify(data));
}

export async function GetWordsByDifficulty(languageId: number, difficultyId: number): Promise<WordViewModel[]> {

    const data: GetWordsByDifficultyModel = { "languageId": languageId, "difficultyId": difficultyId};

    return await POST<WordViewModel[]>('/Course/GetWordsByDifficulty', JSON.stringify(data));
}

export async function GetWordCountByDifficulty(languageId: number, difficultyId: number): Promise<number> {

    const data: GetWordsByDifficultyModel = { "languageId": languageId, "difficultyId": difficultyId};

    return await POST<number>('/Course/GetWordCountByDifficulty', JSON.stringify(data));
}

export async function SetWordDifficulty(difficultyId: number, wordId: string): Promise<boolean> {

    const data: SetWordDifficultyModel = {"difficultyId": difficultyId, "wordId": wordId};

    return await PUT<boolean>('/Course/SetWordDifficulty', JSON.stringify(data));
}

export async function StreamAudio(wordId: string): Promise<void> {

    await CreateAudio(wordId);
}