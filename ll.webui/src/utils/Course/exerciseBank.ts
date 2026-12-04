import { ExerciseViewModel } from '@/utils/Models/models';

export type WordChip = { id: number; word: string };

export function splitWords(text: string): string[] {
  return text.match(/[\p{L}\p{M}'’-]+/gu) ?? [];
}

export function shuffle<T>(items: T[]): T[] {
  const copy = [...items];
  for (let i = copy.length - 1; i > 0; i--) {
    const j = Math.floor(Math.random() * (i + 1));
    [copy[i], copy[j]] = [copy[j], copy[i]];
  }
  return copy;
}

export function buildBank(exercise: ExerciseViewModel): WordChip[] {
  const words = [
    ...splitWords(exercise.translated || ''),
    ...splitWords(exercise.extra || ''),
  ];

  return shuffle(words.map((word, id) => ({ id, word })));
}
