import { describe, it, expect, vi } from 'vitest';
import { splitWords, shuffle, buildBank } from './exerciseBank';
import { ExerciseViewModel } from '@/utils/Models/models';

describe('splitWords', () => {
  it('splits unicode words and keeps apostrophes', () => {
    expect(splitWords("Don't stop café")).toEqual(["Don't", 'stop', 'café']);
  });

  it('returns empty for blank text', () => {
    expect(splitWords('')).toEqual([]);
    expect(splitWords('   ')).toEqual([]);
  });
});

describe('shuffle', () => {
  it('returns a permutation of the same items', () => {
    vi.spyOn(Math, 'random').mockReturnValue(0);
    expect(shuffle([1, 2, 3])).toHaveLength(3);
    expect(shuffle([1, 2, 3]).sort()).toEqual([1, 2, 3]);
    vi.restoreAllMocks();
  });
});

describe('buildBank', () => {
  it('combines translated and extra words', () => {
    const exercise = {
      original: 'hola',
      translated: 'hello world',
      extra: 'bonus',
    } as ExerciseViewModel;

    const bank = buildBank(exercise);
    expect(bank.map((item) => item.word).sort()).toEqual(['bonus', 'hello', 'world']);
  });
});
