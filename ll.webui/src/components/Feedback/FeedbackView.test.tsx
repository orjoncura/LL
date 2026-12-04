import { describe, it, expect, vi, beforeEach } from 'vitest';
import { createRef } from 'react';
import { render, screen, act } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import FeedbackView, { FeedbackViewRef } from './FeedbackView';

vi.mock('next-intl', () => import('@/test/mocks/next-intl'));

describe('FeedbackView', () => {
  beforeEach(() => {
    vi.stubGlobal(
      'Audio',
      class {
        play = vi.fn().mockResolvedValue(undefined);
      }
    );
  });

  it('opens, confirms, and closes via the imperative API', async () => {
    const user = userEvent.setup();
    const onClick = vi.fn();
    const ref = createRef<FeedbackViewRef>();

    render(<FeedbackView ref={ref} title="Notice" body="Details" onClick={onClick} />);
    expect(screen.queryByRole('dialog')).not.toBeInTheDocument();

    await act(async () => {
      ref.current?.open();
    });
    expect(screen.getByRole('dialog')).toBeInTheDocument();
    expect(screen.getByText('Notice')).toBeInTheDocument();

    await user.click(screen.getByRole('button', { name: 'common.ok' }));
    expect(onClick).toHaveBeenCalledTimes(1);
    expect(screen.queryByRole('dialog')).not.toBeInTheDocument();
  });
});
