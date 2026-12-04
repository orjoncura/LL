import { describe, it, expect, vi, beforeEach } from 'vitest';
import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import RegisterUser from './page';

vi.mock('next-intl', () => import('@/test/mocks/next-intl'));
vi.mock('next/navigation', () => import('@/test/mocks/next-navigation'));
vi.mock('next/link', () => ({
  default: ({ children, href }: any) => <a href={href}>{children}</a>,
}));

const register = vi.fn();
vi.mock('@/utils/Controllers/SecurityController', () => ({
  RegisterUser: (...args: unknown[]) => register(...args),
}));

describe('RegisterUser page', () => {
  beforeEach(() => {
    register.mockReset();
    vi.stubGlobal(
      'Audio',
      class {
        play = vi.fn().mockResolvedValue(undefined);
      }
    );
  });

  it('rejects mismatched emails', async () => {
    const user = userEvent.setup();
    render(<RegisterUser />);

    await user.type(screen.getByPlaceholderText('register.email'), 'a@b.com');
    await user.type(screen.getByPlaceholderText('register.confirmEmail'), 'c@d.com');
    await user.click(screen.getByRole('button', { name: 'common.confirm' }));

    expect(await screen.findByText('register.emailsDontMatch')).toBeInTheDocument();
    expect(register).not.toHaveBeenCalled();
  });

  it('calls RegisterUser when emails match', async () => {
    const user = userEvent.setup();
    register.mockResolvedValue(true);
    render(<RegisterUser />);

    await user.type(screen.getByPlaceholderText('register.email'), 'a@b.com');
    await user.type(screen.getByPlaceholderText('register.confirmEmail'), 'a@b.com');
    await user.click(screen.getByRole('button', { name: 'common.confirm' }));

    expect(register).toHaveBeenCalledWith('a@b.com', 'a@b.com');
    expect(await screen.findByText('register.successBody')).toBeInTheDocument();
  });
});
