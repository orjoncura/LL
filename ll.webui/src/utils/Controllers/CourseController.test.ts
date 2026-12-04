import { describe, it, expect, vi, beforeEach } from 'vitest';

const GET = vi.fn();
const POST = vi.fn();
const PUT = vi.fn();
const PATCH = vi.fn();
const DELETE = vi.fn();
const CreateAudio = vi.fn();

vi.mock('@/utils/Security/httpClient', () => ({
  GET: (...args: unknown[]) => GET(...args),
  POST: (...args: unknown[]) => POST(...args),
  PUT: (...args: unknown[]) => PUT(...args),
  PATCH: (...args: unknown[]) => PATCH(...args),
  DELETE: (...args: unknown[]) => DELETE(...args),
  CreateAudio: (...args: unknown[]) => CreateAudio(...args),
}));

describe('CourseController', () => {
  beforeEach(() => {
    vi.resetModules();
    GET.mockReset();
    POST.mockReset();
    PUT.mockReset();
    PATCH.mockReset();
    DELETE.mockReset();
    CreateAudio.mockReset();
  });

  it('normalizes empty keyword responses', async () => {
    GET.mockResolvedValue(null);
    const { GetKeyWords } = await import('./CourseController');
    await expect(GetKeyWords(1)).resolves.toEqual([]);
  });

  it('returns null from Create when id is missing', async () => {
    POST.mockResolvedValue('');
    const { Create } = await import('./CourseController');
    await expect(Create({ title: 'x' })).resolves.toBeNull();
  });

  it('dedupes concurrent GetCourses calls', async () => {
    let resolveFetch: (value: unknown) => void = () => undefined;
    GET.mockImplementation(
      () =>
        new Promise((resolve) => {
          resolveFetch = resolve;
        })
    );

    const { GetCourses } = await import('./CourseController');
    const first = GetCourses(0, 5, 'spanish');
    const second = GetCourses(0, 5, 'spanish');

    expect(GET).toHaveBeenCalledTimes(1);
    resolveFetch({ courses: [{ id: '1' }], totalCount: 1, hasMore: false });

    await expect(first).resolves.toEqual({
      courses: [{ id: '1' }],
      totalCount: 1,
      hasMore: false,
    });
    await expect(second).resolves.toEqual({
      courses: [{ id: '1' }],
      totalCount: 1,
      hasMore: false,
    });
  });

  it('returns empty page when GetCourses response is invalid', async () => {
    GET.mockResolvedValue({ courses: null });
    const { GetCourses } = await import('./CourseController');
    await expect(GetCourses()).resolves.toEqual({ courses: [], totalCount: 0, hasMore: false });
  });

  it('passes StreamAudio through CreateAudio', async () => {
    const { StreamAudio } = await import('./CourseController');
    await StreamAudio('word-1');
    expect(CreateAudio).toHaveBeenCalledWith('word-1');
  });
});
