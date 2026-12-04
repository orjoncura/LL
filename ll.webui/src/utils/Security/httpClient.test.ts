import { describe, it, expect, vi, beforeEach, afterEach } from 'vitest';

vi.mock('@/utils/Models/EnvironmentVariables', () => ({
  getEnv: () => ({
    Application_Name: 'Fluente',
    Version: 'test',
    API_URL: 'https://api.test',
    Token_Storage_Name: 'JWT',
  }),
}));

const removeToken = vi.fn();
vi.mock('@/utils/Security/AuthManager', () => ({
  GetToken: () => localStorage.getItem('JWT'),
  RemoveToken: () => removeToken(),
}));

describe('httpClient', () => {
  const fetchMock = vi.fn();
  const originalLocation = window.location;

  beforeEach(async () => {
    vi.resetModules();
    localStorage.clear();
    removeToken.mockClear();
    fetchMock.mockReset();
    vi.stubGlobal('fetch', fetchMock);
    Object.defineProperty(window, 'location', {
      configurable: true,
      value: { ...originalLocation, replace: vi.fn(), href: 'https://app.test/' },
    });
  });

  afterEach(() => {
    Object.defineProperty(window, 'location', {
      configurable: true,
      value: originalLocation,
    });
    vi.unstubAllGlobals();
  });

  async function load() {
    return import('./httpClient');
  }

  it('returns JSON on successful GET and caches it', async () => {
    fetchMock.mockResolvedValue({
      ok: true,
      status: 200,
      headers: { get: () => 'application/json' },
      json: async () => ({ hello: 'world' }),
    });

    const { GET } = await load();
    await expect(GET('/Course/GetCourses')).resolves.toEqual({ hello: 'world' });
    expect(localStorage.getItem('offline_get_cache_v1:/Course/GetCourses')).toContain('hello');
  });

  it('returns cached GET payload when offline', async () => {
    localStorage.setItem('offline_get_cache_v1:/Course/X', JSON.stringify({ cached: true }));
    fetchMock.mockRejectedValue(new Error('Failed to fetch'));

    const { GET } = await load();
    await expect(GET('/Course/X')).resolves.toEqual({ cached: true });
  });

  it('clears token and redirects on 401', async () => {
    fetchMock.mockResolvedValue({
      ok: false,
      status: 401,
      headers: { get: () => 'application/json' },
    });

    const { GET } = await load();
    await expect(GET('/Course/Y')).resolves.toBeNull();
    expect(removeToken).toHaveBeenCalled();
    expect(window.location.replace).toHaveBeenCalledWith('/');
  });

  it('queues offline non-security writes', async () => {
    fetchMock.mockRejectedValue(new Error('Failed to fetch'));
    const { POST } = await load();
    await expect(POST('/Course/Create', '{"a":1}')).resolves.toBeNull();

    const queue = JSON.parse(localStorage.getItem('offline_request_queue_v1') || '[]');
    expect(queue).toHaveLength(1);
    expect(queue[0].url).toBe('/Course/Create');
  });

  it('does not queue security writes', async () => {
    fetchMock.mockRejectedValue(new Error('Failed to fetch'));
    const { POST } = await load();
    await POST('/Security/Authenticate', '{}');
    expect(localStorage.getItem('offline_request_queue_v1')).toBeNull();
  });

  it('syncs the offline queue', async () => {
    localStorage.setItem(
      'offline_request_queue_v1',
      JSON.stringify([{ url: '/Course/Create', data: '{}', method: 'POST', createdAt: 1 }])
    );
    fetchMock.mockResolvedValue({
      ok: true,
      status: 200,
      headers: { get: () => 'application/json' },
      json: async () => true,
    });

    const { SyncOfflineQueue } = await load();
    await SyncOfflineQueue();
    expect(JSON.parse(localStorage.getItem('offline_request_queue_v1') || '[]')).toEqual([]);
  });
});
