import { describe, it, expect, vi, beforeEach } from 'vitest';
import { render, screen, waitFor } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import Login from './page';

vi.mock('next-intl', () => import('@/test/mocks/next-intl'));
vi.mock('next/link', () => ({
  default: ({ children, href, ...props }: any) => (
    <a href={href} {...props}>
      {children}
    </a>
  ),
}));

const authenticate = vi.fn();
const getLanguagePairs = vi.fn();
const storeToken = vi.fn();

vi.mock('@/utils/Controllers/SecurityController', () => ({
  Authenticate: (...args: unknown[]) => authenticate(...args),
  GetLanguagePairs: (...args: unknown[]) => getLanguagePairs(...args),
}));

vi.mock('@/utils/Security/AuthManager', () => ({
  StoreToken: (...args: unknown[]) => storeToken(...args),
}));

vi.mock('@/i18n/locale', () => ({
  applyKnownLocaleIfNeeded: vi.fn(),
}));

vi.mock('@/utils/Models/EnvironmentVariables', () => ({
  getEnv: () => ({
    Application_Name: 'Fluente',
    Version: 'test',
    API_URL: 'https://api.test',
    Token_Storage_Name: 'JWT',
  }),
}));

describe('Login page', () => {
  beforeEach(() => {
    authenticate.mockReset();
    getLanguagePairs.mockReset();
    storeToken.mockReset();
    vi.stubGlobal(
      'Audio',
      class {
        play = vi.fn().mockResolvedValue(undefined);
      }
    );
  });

  it('shows feedback for invalid email', async () => {
    const user = userEvent.setup();
    const { container } = render(<Login />);
    container.querySelector('form')?.setAttribute('novalidate', 'true');

    await user.type(screen.getByLabelText('login.email'), 'bad');
    await user.type(screen.getByLabelText('login.password'), 'Password!');
    await user.click(screen.getByRole('button', { name: 'login.signIn' }));

    expect(await screen.findByText('login.invalidEmail')).toBeInTheDocument();
    expect(authenticate).not.toHaveBeenCalled();
  });

  it('authenticates and stores token on success', async () => {
    const user = userEvent.setup();
    authenticate.mockResolvedValue({ token: 'jwt-token' });
    getLanguagePairs.mockResolvedValue([
      { id: 1, languageFromId: 1, languageToId: 6, isActive: true },
    ]);
    const assign = vi.fn();
    vi.stubGlobal('location', { ...window.location, assign });

    render(<Login />);
    await user.type(screen.getByLabelText('login.email'), 'user@example.com');
    await user.type(screen.getByLabelText('login.password'), 'Password!');
    await user.click(screen.getByRole('button', { name: 'login.signIn' }));

    await waitFor(() => {
      expect(authenticate).toHaveBeenCalledWith('user@example.com', 'Password!');
      expect(storeToken).toHaveBeenCalledWith('jwt-token');
      expect(assign).toHaveBeenCalledWith('/Course/Create');
    });
  });
});
