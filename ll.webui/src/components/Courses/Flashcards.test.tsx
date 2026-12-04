import { describe, it, expect, vi, beforeEach } from 'vitest';
import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import { FlashcardViewer } from './Flashcards';
import { WordViewModel } from '@/utils/Models/models';

vi.mock('next-intl', () => import('@/test/mocks/next-intl'));

vi.mock('@/utils/Controllers/CourseController', () => ({
  StreamAudio: vi.fn(),
}));

vi.mock('./SwipeCard', () => ({
  SwipeCard: ({ card, onFlip }: any) => (
    <div>
      <div>{card.title}</div>
      <button type="button" onClick={onFlip}>
        flip
      </button>
    </div>
  ),
}));

vi.mock('framer-motion', () => ({
  AnimatePresence: ({ children }: any) => <>{children}</>,
}));

const words: WordViewModel[] = [
  { id: '1', name: 'uno', translation: 'one', importanceRatingId: 1 },
  { id: '2', name: 'dos', translation: 'two', importanceRatingId: 2 },
];

describe('FlashcardViewer', () => {
  beforeEach(() => {
    localStorage.clear();
  });

  it('navigates between cards and stores the flip hint', async () => {
    const user = userEvent.setup();
    render(<FlashcardViewer words={words} />);

    expect(screen.getByText('uno')).toBeInTheDocument();
    expect(screen.getByText(/courses.cardCount/)).toBeInTheDocument();

    await user.click(screen.getByRole('button', { name: 'flip' }));
    expect(localStorage.getItem('flashcards-flip-hint-seen')).toBe('1');

    const buttons = screen.getAllByRole('button');
    const next = buttons.find((btn) => btn.className.includes('flashcard-nav-button-right'));
    expect(next).toBeTruthy();
    await user.click(next!);
    expect(screen.getByText('dos')).toBeInTheDocument();
  });

  it('shows empty state when there are no words', () => {
    render(<FlashcardViewer words={[]} />);
    expect(screen.getByText('courses.noFlashcards')).toBeInTheDocument();
  });
});
