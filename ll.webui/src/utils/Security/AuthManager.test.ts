import { describe, it, expect, vi, beforeEach } from 'vitest';

vi.mock('@/utils/Models/EnvironmentVariables', () => ({
  getEnv: () => ({
    Application_Name: 'Fluente',
    Version: 'test',
    API_URL: 'https://api.test',
    Token_Storage_Name: 'JWT',
  }),
}));

describe('AuthManager', () => {
  beforeEach(() => {
    localStorage.clear();
    vi.resetModules();
  });

  it('stores, reads, and removes the token', async () => {
    const { StoreToken, GetToken, RemoveToken } = await import('./AuthManager');

    expect(GetToken()).toBeNull();
    StoreToken('abc');
    expect(GetToken()).toBe('abc');
    expect(localStorage.getItem('JWT')).toBe('abc');
    RemoveToken();
    expect(GetToken()).toBeNull();
  });
});
