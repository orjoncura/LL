export function mapImportanceToRating(
  importanceId: number
): 'easy' | 'medium' | 'hard' | undefined {
  if (importanceId === 1) return 'easy';
  if (importanceId === 2) return 'medium';
  if (importanceId === 3) return 'hard';
  return undefined;
}
