import { describe, it, expect, vi, beforeEach } from 'vitest';
import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import CompleteUserRegistration from './page';

vi.mock('next-intl', () => import('@/test/mocks/next-intl'));
vi.mock('next/navigation', () => import('@/test/mocks/next-navigation'));
vi.mock('next/link', () => ({
  default: ({ children, href }: any) => <a href={href}>{children}</a>,
}));

const complete = vi.fn();
vi.mock('@/utils/Controllers/SecurityController', () => ({
  CompleteUserRegistration: (...args: unknown[]) => complete(...args),
}));

describe('CompleteUserRegistration page', () => {
  beforeEach(() => {
    complete.mockReset();
    vi.stubGlobal(
      'Audio',
      class {
        play = vi.fn().mockResolvedValue(undefined);
      }
    );
    window.history.pushState({}, '', '/?token=abc&email=user@example.com');
  });

  it('rejects mismatched passwords', async () => {
    const user = userEvent.setup();
    render(<CompleteUserRegistration />);

    await user.type(screen.getByPlaceholderText('common.password'), 'Password!');
    await user.type(screen.getByPlaceholderText('common.confirmPassword'), 'Password@');
    await user.click(screen.getByRole('button', { name: 'common.confirm' }));

    expect(await screen.findByText('registration.passwordsDontMatch')).toBeInTheDocument();
    expect(complete).not.toHaveBeenCalled();
  });

  it('submits when passwords and query params are valid', async () => {
    const user = userEvent.setup();
    complete.mockResolvedValue(true);
    render(<CompleteUserRegistration />);

    await user.type(screen.getByPlaceholderText('common.password'), 'Password!');
    await user.type(screen.getByPlaceholderText('common.confirmPassword'), 'Password!');
    await user.click(screen.getByRole('button', { name: 'common.confirm' }));

    expect(complete).toHaveBeenCalledWith({
      password: 'Password!',
      confirmPassword: 'Password!',
      token: 'abc',
      email: 'user@example.com',
    });
  });
});
