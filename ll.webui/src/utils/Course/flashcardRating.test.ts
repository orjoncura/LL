import { describe, it, expect } from 'vitest';
import { mapImportanceToRating } from './flashcardRating';

describe('mapImportanceToRating', () => {
  it('maps known importance ids', () => {
    expect(mapImportanceToRating(1)).toBe('easy');
    expect(mapImportanceToRating(2)).toBe('medium');
    expect(mapImportanceToRating(3)).toBe('hard');
  });

  it('returns undefined for unknown ids', () => {
    expect(mapImportanceToRating(0)).toBeUndefined();
    expect(mapImportanceToRating(99)).toBeUndefined();
  });
});
