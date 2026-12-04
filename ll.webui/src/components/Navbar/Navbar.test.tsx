import { describe, it, expect, vi, beforeEach } from 'vitest';
import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import Navbar from './Navbar';
import { mockPush } from '@/test/mocks/next-navigation';

vi.mock('next-intl', () => import('@/test/mocks/next-intl'));
vi.mock('next/navigation', () => import('@/test/mocks/next-navigation'));
vi.mock('next/link', () => ({
  default: ({ children, href, ...props }: any) => (
    <a href={href} {...props}>
      {children}
    </a>
  ),
}));

const logOut = vi.fn();
const removeToken = vi.fn();

vi.mock('@/utils/Controllers/SecurityController', () => ({
  LogOut: (...args: unknown[]) => logOut(...args),
}));

vi.mock('@/utils/Security/AuthManager', () => ({
  RemoveToken: (...args: unknown[]) => removeToken(...args),
}));

describe('Navbar', () => {
  beforeEach(() => {
    logOut.mockReset();
    removeToken.mockReset();
    mockPush.mockReset();
  });

  it('logs out and navigates home on success', async () => {
    const user = userEvent.setup();
    logOut.mockResolvedValue(true);

    render(<Navbar />);
    await user.click(screen.getByRole('button', { name: 'nav.logout' }));

    expect(logOut).toHaveBeenCalled();
    expect(removeToken).toHaveBeenCalled();
    expect(mockPush).toHaveBeenCalledWith('/', { scroll: false });
  });

  it('does not clear the token when logout fails', async () => {
    const user = userEvent.setup();
    logOut.mockResolvedValue(false);

    render(<Navbar />);
    await user.click(screen.getByRole('button', { name: 'nav.logout' }));

    expect(removeToken).not.toHaveBeenCalled();
    expect(mockPush).not.toHaveBeenCalled();
  });
});
