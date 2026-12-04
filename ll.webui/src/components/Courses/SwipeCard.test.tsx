import { describe, it, expect, vi } from 'vitest';
import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { SwipeCard } from './SwipeCard';

vi.mock('next-intl', () => import('@/test/mocks/next-intl'));

vi.mock('framer-motion', async () => {
  const React = await import('react');
  return {
    motion: {
      div: React.forwardRef(({ children, onDragEnd, ...props }: any, ref) => (
        <div ref={ref} data-testid={onDragEnd ? 'swipe-wrapper' : 'motion-div'} {...props}>
          {children}
          {onDragEnd ? (
            <>
              <button
                type="button"
                data-testid="drag-right"
                onClick={() => onDragEnd({}, { offset: { x: 150, y: 0 } })}
              >
                drag-right
              </button>
              <button
                type="button"
                data-testid="drag-left"
                onClick={() => onDragEnd({}, { offset: { x: -150, y: 0 } })}
              >
                drag-left
              </button>
            </>
          ) : null}
        </div>
      )),
    },
    useMotionValue: () => ({ get: () => 0, set: vi.fn() }),
    useTransform: () => 0,
  };
});


describe('SwipeCard', () => {
  it('fires flip, audio, and swipe callbacks', async () => {
    const user = userEvent.setup();
    const onSwipe = vi.fn();
    const onFlip = vi.fn();
    const onPlayAudio = vi.fn();

    render(
      <SwipeCard
        card={{ id: 1, title: 'hola', description: 'es', backContent: 'hello' }}
        difficulty="easy"
        onSwipe={onSwipe}
        onFlip={onFlip}
        onPlayAudio={onPlayAudio}
        direction={0}
      />
    );

    await user.click(screen.getAllByTitle('courses.flip')[0]);
    expect(onFlip).toHaveBeenCalled();

    await user.click(screen.getByLabelText('courses.playAudio'));
    expect(onPlayAudio).toHaveBeenCalled();

    await user.click(screen.getByTestId('drag-right'));
    expect(onSwipe).toHaveBeenCalledWith('right');

    await user.click(screen.getByTestId('drag-left'));
    expect(onSwipe).toHaveBeenCalledWith('left');
  });
});
