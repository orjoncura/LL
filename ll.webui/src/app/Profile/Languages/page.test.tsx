import { describe, it, expect, vi, beforeEach } from 'vitest';
import { render, screen, waitFor, within } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import LanguagesPage from './page';

vi.mock('next-intl', () => import('@/test/mocks/next-intl'));
vi.mock('next/navigation', () => import('@/test/mocks/next-navigation'));

vi.mock('@/components/Navbar/Navbar', () => ({
  default: () => <div data-testid="navbar" />,
}));

vi.mock('@/i18n/locale', () => ({
  languageName: (id: number) => `Lang-${id}`,
  applyKnownLocaleIfNeeded: vi.fn(),
}));

const getLanguages = vi.fn();
const getLanguagePairs = vi.fn();
const addLanguagePair = vi.fn();

vi.mock('@/utils/Controllers/SecurityController', () => ({
  GetLanguages: (...args: unknown[]) => getLanguages(...args),
  GetLanguagePairs: (...args: unknown[]) => getLanguagePairs(...args),
  AddLanguagePair: (...args: unknown[]) => addLanguagePair(...args),
  ActivateLanguagePair: vi.fn(),
  LogOut: vi.fn(),
}));

vi.mock('@/utils/Security/AuthManager', () => ({
  RemoveToken: vi.fn(),
}));

describe('Languages page', () => {
  beforeEach(() => {
    getLanguages.mockResolvedValue([
      { id: 1, name: 'Spanish' },
      { id: 6, name: 'English' },
    ]);
    getLanguagePairs.mockResolvedValue([]);
    addLanguagePair.mockReset();
    vi.stubGlobal('location', {
      ...window.location,
      assign: vi.fn(),
    });
  });

  it('requires both languages before saving', async () => {
    const user = userEvent.setup();
    render(<LanguagesPage />);

    await waitFor(() => {
      expect(screen.getByRole('button', { name: 'languages.add' })).toBeInTheDocument();
    });

    await user.click(screen.getByRole('button', { name: 'languages.add' }));
    expect(screen.getAllByText('languages.required').length).toBeGreaterThan(0);
    expect(addLanguagePair).not.toHaveBeenCalled();
  });

  it('saves a valid language pair', async () => {
    const user = userEvent.setup();
    addLanguagePair.mockResolvedValue(true);
    render(<LanguagesPage />);

    await waitFor(() => {
      expect(screen.getByText('languages.known')).toBeInTheDocument();
    });

    const knownCard = screen.getByText('languages.known').parentElement!;
    const learnCard = screen.getByText('languages.learn').parentElement!;

    await user.click(within(knownCard).getByRole('button', { name: 'Lang-6' }));
    await user.click(within(learnCard).getByRole('button', { name: 'Lang-1' }));
    await user.click(screen.getByRole('button', { name: 'languages.add' }));

    await waitFor(() => {
      expect(addLanguagePair).toHaveBeenCalledWith(1, 6);
    });
  });
});
