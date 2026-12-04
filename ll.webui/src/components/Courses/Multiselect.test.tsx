import { describe, it, expect, vi, beforeEach } from 'vitest';
import { render, screen } from '@testing-library/react';
import userEvent from '@testing-library/user-event';
import Multiselect from './Multiselect';
import { WordViewModel } from '@/utils/Models/models';

vi.mock('next-intl', () => import('@/test/mocks/next-intl'));

vi.mock('@/utils/Controllers/CourseController', () => ({
  StreamAudio: vi.fn(),
}));

vi.mock('@/utils/Course/multiselectPairs', () => ({
  buildMultiselectPairs: () => [
    {
      column1: ['hola', 'adios'],
      column2: ['hello', 'goodbye'],
    },
  ],
}));

const words: WordViewModel[] = [
  { id: '1', name: 'hola', translation: 'hello', importanceRatingId: 1 },
  { id: '2', name: 'adios', translation: 'goodbye', importanceRatingId: 1 },
];

describe('Multiselect', () => {
  beforeEach(() => {
    vi.clearAllMocks();
  });

  it('matches words and calls onDone when the round completes', async () => {
    const user = userEvent.setup();
    const onDone = vi.fn();
    render(<Multiselect words={words} onDone={onDone} />);

    await user.click(screen.getByText('hola'));
    await user.click(screen.getByText('hello'));
    expect(screen.getByText('Correct match!')).toBeInTheDocument();

    await user.click(screen.getByText('adios'));
    await user.click(screen.getByText('goodbye'));
    expect(onDone).toHaveBeenCalledTimes(1);
  });

  it('shows an error toast on incorrect match', async () => {
    const user = userEvent.setup();
    render(<Multiselect words={words} onDone={vi.fn()} />);

    await user.click(screen.getByText('hola'));
    await user.click(screen.getByText('goodbye'));
    expect(screen.getByText('Incorrect match! Try again.')).toBeInTheDocument();
  });
});
