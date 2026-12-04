import { describe, it, expect, vi, beforeEach } from 'vitest';
import { render, waitFor } from '@testing-library/react';
import ProtectedLayout from './ProtectedLayout';

const getToken = vi.fn();
const getLanguagePairs = vi.fn();
const syncOfflineQueue = vi.fn();
const applyKnownLocaleIfNeeded = vi.fn();

vi.mock('next/navigation', () => ({
  usePathname: () => '/Course/Create',
}));

vi.mock('@/utils/Security/AuthManager', () => ({
  GetToken: () => getToken(),
}));

vi.mock('@/utils/Controllers/SecurityController', () => ({
  GetLanguagePairs: (...args: unknown[]) => getLanguagePairs(...args),
}));

vi.mock('@/utils/Security/httpClient', () => ({
  SyncOfflineQueue: (...args: unknown[]) => syncOfflineQueue(...args),
}));

vi.mock('@/i18n/locale', () => ({
  applyKnownLocaleIfNeeded: (...args: unknown[]) => applyKnownLocaleIfNeeded(...args),
}));

vi.mock('./System/ServiceWorkerRegistration', () => ({
  default: () => null,
}));

vi.mock('./System/CourseReadyWatcher', () => ({
  default: () => <div data-testid="course-ready-watcher" />,
}));

describe('ProtectedLayout', () => {
  beforeEach(() => {
    getToken.mockReset();
    getLanguagePairs.mockReset();
    syncOfflineQueue.mockReset();
    applyKnownLocaleIfNeeded.mockReset();
    vi.stubGlobal('location', {
      ...window.location,
      replace: vi.fn(),
      reload: vi.fn(),
      pathname: '/Course/Create',
      assign: vi.fn(),
    });
  });

  it('redirects unauthenticated users away from protected pages', async () => {
    getToken.mockReturnValue(null);
    render(
      <ProtectedLayout>
        <div>secret</div>
      </ProtectedLayout>
    );

    await waitFor(() => {
      expect(window.location.replace).toHaveBeenCalledWith('/');
    });
  });

  it('renders children when authenticated with an active language pair', async () => {
    getToken.mockReturnValue('token');
    getLanguagePairs.mockResolvedValue([
      { id: 1, languageFromId: 1, languageToId: 6, isActive: true },
    ]);
    applyKnownLocaleIfNeeded.mockReturnValue(false);

    const { findByText, findByTestId } = render(
      <ProtectedLayout>
        <div>secret</div>
      </ProtectedLayout>
    );

    expect(await findByText('secret')).toBeInTheDocument();
    expect(await findByTestId('course-ready-watcher')).toBeInTheDocument();
  });
});
