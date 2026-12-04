import { describe, it, expect, vi } from 'vitest';
import { buildMultiselectPairs, shuffle } from './multiselectPairs';
import { WordViewModel } from '@/utils/Models/models';

function word(partial: Partial<WordViewModel> & Pick<WordViewModel, 'id' | 'name'>): WordViewModel {
  return {
    importanceRatingId: 1,
    translation: 't',
    ...partial,
  };
}

describe('shuffle', () => {
  it('keeps the same items', () => {
    vi.spyOn(Math, 'random').mockReturnValue(0);
    expect(shuffle(['a', 'b', 'c']).sort()).toEqual(['a', 'b', 'c']);
    vi.restoreAllMocks();
  });
});

describe('buildMultiselectPairs', () => {
  it('returns empty when no matchable words', () => {
    expect(buildMultiselectPairs([])).toEqual([]);
    expect(buildMultiselectPairs([word({ id: '1', name: 'x', translation: '' })])).toEqual([]);
  });

  it('builds batches with unique translations per round', () => {
    vi.spyOn(Math, 'random').mockReturnValue(0);
    const pairs = buildMultiselectPairs([
      word({ id: '1', name: 'hola', translation: 'hello' }),
      word({ id: '2', name: 'adios', translation: 'goodbye' }),
      word({ id: '3', name: 'hola2', translation: 'hello' }),
    ]);

    expect(pairs.length).toBeGreaterThan(0);
    expect(pairs[0].column1).toContain('hola');
    expect(pairs[0].column2).toHaveLength(pairs[0].column1.length);
    vi.restoreAllMocks();
  });
});
