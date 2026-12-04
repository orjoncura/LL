import { describe, it, expect, vi, beforeEach } from 'vitest';

const POST = vi.fn();
const GET = vi.fn();
const PATCH = vi.fn();

vi.mock('@/utils/Security/httpClient', () => ({
  POST: (...args: unknown[]) => POST(...args),
  GET: (...args: unknown[]) => GET(...args),
  PATCH: (...args: unknown[]) => PATCH(...args),
}));

describe('SecurityController', () => {
  beforeEach(() => {
    POST.mockReset();
    GET.mockReset();
    PATCH.mockReset();
  });

  it('Authenticate posts login credentials', async () => {
    POST.mockResolvedValue({ token: 't' });
    const { Authenticate } = await import('./SecurityController');
    await Authenticate('a@b.com', 'Secret!');
    expect(POST).toHaveBeenCalledWith(
      '/Security/Authenticate',
      JSON.stringify({ email: 'a@b.com', password: 'Secret!' })
    );
  });

  it('RegisterUser posts email confirmation payload', async () => {
    POST.mockResolvedValue(true);
    const { RegisterUser } = await import('./SecurityController');
    await RegisterUser('a@b.com', 'a@b.com');
    expect(POST).toHaveBeenCalledWith(
      '/Security/RegisterUser',
      JSON.stringify({ email: 'a@b.com', confirmEmail: 'a@b.com' })
    );
  });

  it('ActivateLanguagePair patches the pair id', async () => {
    PATCH.mockResolvedValue(true);
    const { ActivateLanguagePair } = await import('./SecurityController');
    await ActivateLanguagePair(42);
    expect(PATCH).toHaveBeenCalledWith(
      '/Security/ActivateLanguagePair',
      JSON.stringify({ userLanguageId: 42 })
    );
  });

  it('GetProfileDetails and GetLanguages use GET', async () => {
    GET.mockResolvedValueOnce({ email: 'a@b.com' }).mockResolvedValueOnce([]);
    const { GetProfileDetails, GetLanguages } = await import('./SecurityController');
    await GetProfileDetails();
    await GetLanguages();
    expect(GET).toHaveBeenNthCalledWith(1, '/Security/GetProfileDetails');
    expect(GET).toHaveBeenNthCalledWith(2, '/Security/GetLanguages');
  });

  it('LogOut posts empty body', async () => {
    POST.mockResolvedValue(true);
    const { LogOut } = await import('./SecurityController');
    await LogOut();
    expect(POST).toHaveBeenCalledWith('/Security/Logout', '');
  });
});
