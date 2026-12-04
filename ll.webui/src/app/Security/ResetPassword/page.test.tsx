import { describe, it, expect, vi, beforeEach } from 'vitest';
import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import ResetPassword from './page';

vi.mock('next-intl', () => import('@/test/mocks/next-intl'));
vi.mock('next/navigation', () => import('@/test/mocks/next-navigation'));
vi.mock('@/utils/Models/EnvironmentVariables', () => ({
  getEnv: () => ({
    Application_Name: 'Fluente',
    Version: 'test',
    API_URL: 'https://api.test',
    Token_Storage_Name: 'JWT',
  }),
}));

const reset = vi.fn();
vi.mock('@/utils/Controllers/SecurityController', () => ({
  ResetPassword: (...args: unknown[]) => reset(...args),
}));

describe('ResetPassword page', () => {
  beforeEach(() => {
    reset.mockReset();
    vi.stubGlobal(
      'Audio',
      class {
        play = vi.fn().mockResolvedValue(undefined);
      }
    );
  });

  it('shows feedback for invalid email', async () => {
    const user = userEvent.setup();
    render(<ResetPassword />);

    await user.type(screen.getByPlaceholderText('reset.email'), 'bad');
    await user.click(screen.getByRole('button', { name: 'common.submit' }));

    expect(await screen.findByText('reset.invalidEmail')).toBeInTheDocument();
    expect(reset).not.toHaveBeenCalled();
  });

  it('submits a valid email', async () => {
    const user = userEvent.setup();
    reset.mockResolvedValue(true);
    render(<ResetPassword />);

    await user.type(screen.getByPlaceholderText('reset.email'), 'user@example.com');
    await user.click(screen.getByRole('button', { name: 'common.submit' }));

    expect(reset).toHaveBeenCalledWith('user@example.com');
    expect(await screen.findByText('reset.successBody')).toBeInTheDocument();
  });
});
