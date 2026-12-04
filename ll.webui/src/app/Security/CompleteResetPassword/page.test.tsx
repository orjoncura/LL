import { describe, it, expect, vi, beforeEach } from 'vitest';
import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import CompleteResetPassword from './page';

vi.mock('next-intl', () => import('@/test/mocks/next-intl'));
vi.mock('next/navigation', () => import('@/test/mocks/next-navigation'));
vi.mock('next/link', () => ({
  default: ({ children, href }: any) => <a href={href}>{children}</a>,
}));

const complete = vi.fn();
vi.mock('@/utils/Controllers/SecurityController', () => ({
  CompletePasswordReset: (...args: unknown[]) => complete(...args),
}));

describe('CompleteResetPassword page', () => {
  beforeEach(() => {
    complete.mockReset();
    vi.stubGlobal(
      'Audio',
      class {
        play = vi.fn().mockResolvedValue(undefined);
      }
    );
    window.history.pushState({}, '', '/?token=&email=user@example.com');
  });

  it('rejects missing token', async () => {
    const user = userEvent.setup();
    render(<CompleteResetPassword />);

    await user.type(screen.getByPlaceholderText('common.password'), 'Password!');
    await user.type(screen.getByPlaceholderText('common.confirmPassword'), 'Password!');
    await user.click(screen.getByRole('button', { name: 'common.confirm' }));

    expect(await screen.findByText('registration.invalidToken')).toBeInTheDocument();
    expect(complete).not.toHaveBeenCalled();
  });
});
