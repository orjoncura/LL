-- For each high-importance English keyword, insert the linked Albanian word.
-- Albanian is the source word (LanguageId = 3). The WordLink is the English keyword.
--
-- LanguageId: Albanian = 3, English = 1
-- ImportanceRatingId: High = 1
-- CreatedById: Admin = -1
-- Blobs: empty audio placeholder (regenerate TTS later if needed)
--
-- A few English keywords share one Albanian word (a/an/one, his/its, good/well).
-- Safe to re-run: existing words are upgraded to High; missing links/meanings are added.

BEGIN;

DO $$
DECLARE
  r RECORD;
  v_word_id integer;
  v_blob_id integer;
  v_meaning_id integer;
  v_user_id integer := -1;
  v_albanian integer := 3;
  v_english integer := 1;
  v_high integer := 1;
BEGIN
  FOR r IN
    SELECT * FROM (VALUES
      ('i',          'the',              8, 'the definite article'),
      ('është',      'be',               2, 'to exist or occur'),
      ('të',         'to',               6, 'toward; used before a verb'),
      ('së',         'of',               6, 'belonging to or relating to'),
      ('dhe',        'and',              4, 'also; in addition'),
      ('një',        'a / an / one',     8, 'the indefinite article; the number 1'),
      ('në',         'in',               6, 'inside or within'),
      ('që',         'that',             7, 'used to identify a person or thing'),
      ('kam',        'have',             2, 'to possess or hold'),
      ('unë',        'i',                7, 'the speaker'),
      ('atë',        'it',               7, 'a thing already mentioned'),
      ('për',        'for',              6, 'intended to belong to'),
      ('nuk',        'not',              4, 'used to make a statement negative'),
      ('mbi',        'on',               6, 'touching or covering a surface'),
      ('me',         'with',             6, 'accompanied by'),
      ('ai',         'he',               7, 'a male person already mentioned'),
      ('ashtu',      'as',               4, 'in the way that'),
      ('ti',         'you',              7, 'the person being spoken to'),
      ('bëj',        'do',               2, 'to perform an action'),
      ('tek',        'at',               6, 'in a particular place or time'),
      ('ky',         'this',             8, 'the thing nearby'),
      ('por',        'but',              4, 'however; except'),
      ('tij',        'his / its',        8, 'belonging to him or it'),
      ('prej',       'by',               6, 'near; through the means of'),
      ('nga',        'from',             6, 'starting at'),
      ('ata',        'they',             7, 'people or things already mentioned'),
      ('ne',         'we',               7, 'the speaker and others'),
      ('thotë',      'say',              2, 'to speak words'),
      ('saj',        'her',              8, 'belonging to her; a female person'),
      ('ajo',        'she',              7, 'a female person already mentioned'),
      ('ose',        'or',               4, 'used to link alternatives'),
      ('një',        'a / an / one',     8, 'the indefinite article before a vowel sound'),
      ('do',         'will',             2, 'used to talk about the future'),
      ('im',         'my',               8, 'belonging to me'),
      ('një',        'a / an / one',     8, 'the number 1; a single thing'),
      ('gjithë',     'all',              8, 'the whole amount'),
      ('doja',       'would',            2, 'used for hypothetical or polite statements'),
      ('aty',        'there',            4, 'in that place'),
      ('tyre',       'their',            8, 'belonging to them'),
      ('çfarë',      'what',             7, 'asking for information'),
      ('kështu',     'so',               4, 'to such a degree; therefore'),
      ('lart',       'up',               4, 'toward a higher place'),
      ('jashtë',     'out',              4, 'away from the inside'),
      ('nëse',       'if',               4, 'on the condition that'),
      ('rreth',      'about',            6, 'on the subject of'),
      ('kush',       'who',              7, 'which person'),
      ('marr',       'get',              2, 'to obtain or receive'),
      ('cili',       'which',            8, 'asking or specifying a choice'),
      ('shkoj',      'go',               2, 'to move or travel'),
      ('mua',        'me',               7, 'the speaker as object'),
      ('kur',        'when',             4, 'at what time'),
      ('bën',        'make',             2, 'to create or cause'),
      ('mund',       'can',              2, 'to be able to'),
      ('pëlqej',     'like',             6, 'similar to; to be fond of'),
      ('kohë',       'time',             1, 'a point or period when something happens'),
      ('jo',         'no',               8, 'not any; a refusal'),
      ('sapo',       'just',             4, 'exactly; only a moment ago'),
      ('atij',       'him',              7, 'a male person as object'),
      ('di',         'know',             2, 'to have information in your mind'),
      ('merr',       'take',             2, 'to get hold of something'),
      ('njerëz',     'people',           1, 'human beings in general'),
      ('brenda',     'into',             6, 'to the inside of'),
      ('vit',        'year',             1, 'a period of twelve months'),
      ('yt',         'your',             8, 'belonging to you'),
      ('mirë',       'good / well',      3, 'of high quality or the right kind; in a good way'),
      ('disa',       'some',             8, 'an unspecified amount'),
      ('mundja',     'could',            2, 'was able to; polite possibility'),
      ('atyre',      'them',             7, 'people or things as object'),
      ('shoh',       'see',              2, 'to notice with the eyes'),
      ('tjetër',     'other',            3, 'different from the one already mentioned'),
      ('sesa',       'than',             6, 'used to compare'),
      ('pastaj',     'then',             4, 'at that time; after that'),
      ('tani',       'now',              4, 'at the present time'),
      ('shiko',      'look',             2, 'to direct your eyes at something'),
      ('vetëm',      'only',             4, 'and no one or nothing else'),
      ('vij',        'come',             2, 'to move toward the speaker'),
      ('tij',        'his / its',        8, 'belonging to it'),
      ('sipër',      'over',             6, 'above; across'),
      ('mendoj',     'think',            2, 'to have an idea or opinion'),
      ('gjithashtu', 'also',             4, 'in addition'),
      ('prapa',      'back',             4, 'in the direction you came from'),
      ('pas',        'after',            6, 'later than'),
      ('përdor',     'use',              2, 'to put something into action'),
      ('dy',         'two',              8, 'the number 2'),
      ('si',         'how',              4, 'in what way'),
      ('ynë',        'our',              8, 'belonging to us'),
      ('punë',       'work',             1, 'activity done to achieve something'),
      ('parë',       'first',            3, 'coming before all others'),
      ('mënyrë',     'way',              1, 'a method or a road'),
      ('edhe',       'even',             4, 'used to stress something unexpected'),
      ('ri',         'new',              3, 'recently made or discovered'),
      ('dua',        'want',             2, 'to desire something'),
      ('sepse',      'because',          4, 'for the reason that'),
      ('ndonjë',     'any',              8, 'one or some, no matter which'),
      ('këto',       'these',            8, 'the things nearby'),
      ('jap',        'give',             2, 'to hand something to someone'),
      ('ditë',       'day',              1, 'a period of twenty-four hours'),
      ('shumica',    'most',             8, 'the greatest amount'),
      ('na',         'us',               7, 'the speaker and others as object')
    ) AS t(name, translation, type_id, definition)
  LOOP
    SELECT w."Id"
    INTO v_word_id
    FROM "Words" w
    WHERE lower(w."Name") = lower(r.name)
      AND w."LanguageId" = v_albanian
    LIMIT 1;

    IF v_word_id IS NULL THEN
      INSERT INTO "Blobs" ("Content")
      VALUES ('\x'::bytea)
      RETURNING "Id" INTO v_blob_id;

      INSERT INTO "Words" (
        "Name",
        "BlobId",
        "LanguageId",
        "ImportanceRatingId",
        "IsActive",
        "CreatedById",
        "CreatedDate"
      )
      VALUES (
        lower(r.name),
        v_blob_id,
        v_albanian,
        v_high,
        true,
        v_user_id,
        NOW()
      )
      RETURNING "Id" INTO v_word_id;
    ELSE
      UPDATE "Words"
      SET "ImportanceRatingId" = v_high
      WHERE "Id" = v_word_id
        AND "ImportanceRatingId" <> v_high;
    END IF;

    IF NOT EXISTS (
      SELECT 1
      FROM "WordLinks" wl
      WHERE wl."WordId" = v_word_id
        AND wl."LanguageId" = v_english
        AND wl."IsActive" = true
    ) THEN
      INSERT INTO "WordLinks" (
        "WordId",
        "Value",
        "LanguageId",
        "IsActive",
        "CreatedById",
        "CreatedDate"
      )
      VALUES (
        v_word_id,
        r.translation,
        v_english,
        true,
        v_user_id,
        NOW()
      );
    END IF;

    SELECT wm."Id"
    INTO v_meaning_id
    FROM "WordMeanings" wm
    WHERE wm."WordId" = v_word_id
      AND wm."IsActive" = true
    LIMIT 1;

    IF v_meaning_id IS NULL THEN
      INSERT INTO "WordMeanings" (
        "WordId",
        "TypeId",
        "IsActive",
        "CreatedById",
        "CreatedDate"
      )
      VALUES (
        v_word_id,
        r.type_id,
        true,
        v_user_id,
        NOW()
      )
      RETURNING "Id" INTO v_meaning_id;

      INSERT INTO "WordDefinitions" (
        "Value",
        "WordMeaningId",
        "IsActive",
        "CreatedById",
        "CreatedDate"
      )
      VALUES (
        r.definition,
        v_meaning_id,
        true,
        v_user_id,
        NOW()
      );
    END IF;

    v_word_id := NULL;
    v_meaning_id := NULL;
  END LOOP;
END $$;

COMMIT;
