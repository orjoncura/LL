import { describe, it, expect, vi, beforeEach, afterEach } from 'vitest';
import { render, screen, act } from '@testing-library/react';
import { useToast } from './Toast';

function Probe() {
  const { showToast, ToastContainer } = useToast();
  return (
    <div>
      <button type="button" onClick={() => showToast('first')}>
        show-first
      </button>
      <button type="button" onClick={() => showToast('second')}>
        show-second
      </button>
      <ToastContainer />
    </div>
  );
}

describe('useToast', () => {
  beforeEach(() => {
    vi.useFakeTimers();
  });

  afterEach(() => {
    vi.useRealTimers();
  });

  it('shows a toast and replaces the previous one', async () => {
    render(<Probe />);
    await act(async () => {
      screen.getByRole('button', { name: 'show-first' }).click();
    });
    expect(screen.getByRole('status')).toHaveTextContent('first');

    await act(async () => {
      screen.getByRole('button', { name: 'show-second' }).click();
    });
    expect(screen.getAllByRole('status')).toHaveLength(1);
    expect(screen.getByRole('status')).toHaveTextContent('second');
  });

  it('auto-dismisses after 8 seconds', async () => {
    render(<Probe />);
    await act(async () => {
      screen.getByRole('button', { name: 'show-first' }).click();
    });
    expect(screen.getByRole('status')).toBeInTheDocument();

    await act(async () => {
      vi.advanceTimersByTime(8000);
    });
    expect(screen.queryByRole('status')).not.toBeInTheDocument();
  });
});
