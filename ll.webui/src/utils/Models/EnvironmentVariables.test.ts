import { describe, it, expect, afterEach } from 'vitest';

afterEach(() => {
  delete process.env.NEXT_PUBLIC_Version;
  delete process.env.NEXT_PUBLIC_API_URL;
});

describe('getEnv', () => {
  it('returns defaults and public env values', async () => {
    process.env.NEXT_PUBLIC_Version = '1.2.3';
    process.env.NEXT_PUBLIC_API_URL = 'https://api.example';

    const { getEnv } = await import('./EnvironmentVariables');
    expect(getEnv()).toEqual({
      Application_Name: 'Fluente',
      Version: '1.2.3',
      API_URL: 'https://api.example',
      Token_Storage_Name: 'JWT',
    });
  });
});
