import { WordViewModel } from '@/utils/Models/models';

export type MultiselectPairBatch = { column1: string[]; column2: string[] };

export function shuffle(array: string[]): string[] {
  const shuffled = [...array];

  for (let i = shuffled.length - 1; i > 0; i--) {
    const j = Math.floor(Math.random() * (i + 1));
    [shuffled[i], shuffled[j]] = [shuffled[j], shuffled[i]];
  }

  return shuffled;
}

export function buildMultiselectPairs(words: WordViewModel[]): MultiselectPairBatch[] {
  const matchable = words.filter(w =>
    w.name?.trim() && (w.translation?.trim() ?? '').length > 0
  );

  if (matchable.length === 0)
    return [];

  const frequency = new Map<string, number>();
  for (const translation of matchable.map(kw => kw.translation!.trim()))
    frequency.set(translation, (frequency.get(translation) || 0) + 1);

  const maxCount = Math.max(...Array.from(frequency.values()));
  const batchSize = Math.min(10, Math.max(1, Math.round(matchable.length / maxCount)));
  const keyWordsPairs: MultiselectPairBatch[] = [];
  const usedNames = new Set<string>();

  for (let i = 0; i < maxCount; i++) {
    const list: WordViewModel[] = [];
    const usedTranslationsThisRound = new Set<string>();

    for (let j = 0; j < batchSize; j++) {
      const firstNewItem = matchable.find(k => {
        const translation = k.translation!.trim();
        return !usedNames.has(k.name) && !usedTranslationsThisRound.has(translation);
      });

      if (!firstNewItem)
        break;

      list.push(firstNewItem);
      usedNames.add(firstNewItem.name);
      usedTranslationsThisRound.add(firstNewItem.translation!.trim());
    }

    if (list.length === 0)
      break;

    keyWordsPairs.push({
      column1: list.map(w => w.name),
      column2: shuffle(list.map(w => w.translation!.trim())),
    });
  }

  return keyWordsPairs;
}
