-- Seed the top 100 English words with ImportanceRating = High (Id = 1).
-- Also creates an English WordLink plus a basic meaning/definition
-- so GetKeyWords and flashcards can resolve them.
--
-- LanguageId: English = 1
-- ImportanceRatingId: High = 1
-- CreatedById: Admin = -1
-- Blobs: empty audio placeholder (regenerate TTS later if needed)
--
-- Safe to re-run: existing words are upgraded to High; missing links/meanings are added.

BEGIN;

DO $$
DECLARE
  r RECORD;
  v_word_id integer;
  v_blob_id integer;
  v_meaning_id integer;
  v_user_id integer := -1;
  v_english integer := 1;
  v_high integer := 1;
BEGIN
  FOR r IN
    SELECT * FROM (VALUES
      ('the', 'the definite article', 8, 'the definite article'),
      ('be', 'to exist or occur', 2, 'to exist or occur'),
      ('to', 'toward; used before a verb', 6, 'toward; used before a verb'),
      ('of', 'belonging to or relating to', 6, 'belonging to or relating to'),
      ('and', 'also; in addition', 4, 'also; in addition'),
      ('a', 'the indefinite article', 8, 'the indefinite article'),
      ('in', 'inside or within', 6, 'inside or within'),
      ('that', 'used to identify a person or thing', 7, 'used to identify a person or thing'),
      ('have', 'to possess or hold', 2, 'to possess or hold'),
      ('i', 'the speaker', 7, 'the speaker'),
      ('it', 'a thing already mentioned', 7, 'a thing already mentioned'),
      ('for', 'intended to belong to', 6, 'intended to belong to'),
      ('not', 'used to make a statement negative', 4, 'used to make a statement negative'),
      ('on', 'touching or covering a surface', 6, 'touching or covering a surface'),
      ('with', 'accompanied by', 6, 'accompanied by'),
      ('he', 'a male person already mentioned', 7, 'a male person already mentioned'),
      ('as', 'in the way that', 4, 'in the way that'),
      ('you', 'the person being spoken to', 7, 'the person being spoken to'),
      ('do', 'to perform an action', 2, 'to perform an action'),
      ('at', 'in a particular place or time', 6, 'in a particular place or time'),
      ('this', 'the thing nearby', 8, 'the thing nearby'),
      ('but', 'however; except', 4, 'however; except'),
      ('his', 'belonging to him', 8, 'belonging to him'),
      ('by', 'near; through the means of', 6, 'near; through the means of'),
      ('from', 'starting at', 6, 'starting at'),
      ('they', 'people or things already mentioned', 7, 'people or things already mentioned'),
      ('we', 'the speaker and others', 7, 'the speaker and others'),
      ('say', 'to speak words', 2, 'to speak words'),
      ('her', 'belonging to her; a female person', 8, 'belonging to her; a female person'),
      ('she', 'a female person already mentioned', 7, 'a female person already mentioned'),
      ('or', 'used to link alternatives', 4, 'used to link alternatives'),
      ('an', 'the indefinite article before a vowel sound', 8, 'the indefinite article before a vowel sound'),
      ('will', 'used to talk about the future', 2, 'used to talk about the future'),
      ('my', 'belonging to me', 8, 'belonging to me'),
      ('one', 'the number 1; a single thing', 8, 'the number 1; a single thing'),
      ('all', 'the whole amount', 8, 'the whole amount'),
      ('would', 'used for hypothetical or polite statements', 2, 'used for hypothetical or polite statements'),
      ('there', 'in that place', 4, 'in that place'),
      ('their', 'belonging to them', 8, 'belonging to them'),
      ('what', 'asking for information', 7, 'asking for information'),
      ('so', 'to such a degree; therefore', 4, 'to such a degree; therefore'),
      ('up', 'toward a higher place', 4, 'toward a higher place'),
      ('out', 'away from the inside', 4, 'away from the inside'),
      ('if', 'on the condition that', 4, 'on the condition that'),
      ('about', 'on the subject of', 6, 'on the subject of'),
      ('who', 'which person', 7, 'which person'),
      ('get', 'to obtain or receive', 2, 'to obtain or receive'),
      ('which', 'asking or specifying a choice', 8, 'asking or specifying a choice'),
      ('go', 'to move or travel', 2, 'to move or travel'),
      ('me', 'the speaker as object', 7, 'the speaker as object'),
      ('when', 'at what time', 4, 'at what time'),
      ('make', 'to create or cause', 2, 'to create or cause'),
      ('can', 'to be able to', 2, 'to be able to'),
      ('like', 'similar to; to be fond of', 6, 'similar to; to be fond of'),
      ('time', 'a point or period when something happens', 1, 'a point or period when something happens'),
      ('no', 'not any; a refusal', 8, 'not any; a refusal'),
      ('just', 'exactly; only a moment ago', 4, 'exactly; only a moment ago'),
      ('him', 'a male person as object', 7, 'a male person as object'),
      ('know', 'to have information in your mind', 2, 'to have information in your mind'),
      ('take', 'to get hold of something', 2, 'to get hold of something'),
      ('people', 'human beings in general', 1, 'human beings in general'),
      ('into', 'to the inside of', 6, 'to the inside of'),
      ('year', 'a period of twelve months', 1, 'a period of twelve months'),
      ('your', 'belonging to you', 8, 'belonging to you'),
      ('good', 'of high quality or the right kind', 3, 'of high quality or the right kind'),
      ('some', 'an unspecified amount', 8, 'an unspecified amount'),
      ('could', 'was able to; polite possibility', 2, 'was able to; polite possibility'),
      ('them', 'people or things as object', 7, 'people or things as object'),
      ('see', 'to notice with the eyes', 2, 'to notice with the eyes'),
      ('other', 'different from the one already mentioned', 3, 'different from the one already mentioned'),
      ('than', 'used to compare', 6, 'used to compare'),
      ('then', 'at that time; after that', 4, 'at that time; after that'),
      ('now', 'at the present time', 4, 'at the present time'),
      ('look', 'to direct your eyes at something', 2, 'to direct your eyes at something'),
      ('only', 'and no one or nothing else', 4, 'and no one or nothing else'),
      ('come', 'to move toward the speaker', 2, 'to move toward the speaker'),
      ('its', 'belonging to it', 8, 'belonging to it'),
      ('over', 'above; across', 6, 'above; across'),
      ('think', 'to have an idea or opinion', 2, 'to have an idea or opinion'),
      ('also', 'in addition', 4, 'in addition'),
      ('back', 'in the direction you came from', 4, 'in the direction you came from'),
      ('after', 'later than', 6, 'later than'),
      ('use', 'to put something into action', 2, 'to put something into action'),
      ('two', 'the number 2', 8, 'the number 2'),
      ('how', 'in what way', 4, 'in what way'),
      ('our', 'belonging to us', 8, 'belonging to us'),
      ('work', 'activity done to achieve something', 1, 'activity done to achieve something'),
      ('first', 'coming before all others', 3, 'coming before all others'),
      ('well', 'in a good way', 4, 'in a good way'),
      ('way', 'a method or a road', 1, 'a method or a road'),
      ('even', 'used to stress something unexpected', 4, 'used to stress something unexpected'),
      ('new', 'recently made or discovered', 3, 'recently made or discovered'),
      ('want', 'to desire something', 2, 'to desire something'),
      ('because', 'for the reason that', 4, 'for the reason that'),
      ('any', 'one or some, no matter which', 8, 'one or some, no matter which'),
      ('these', 'the things nearby', 8, 'the things nearby'),
      ('give', 'to hand something to someone', 2, 'to hand something to someone'),
      ('day', 'a period of twenty-four hours', 1, 'a period of twenty-four hours'),
      ('most', 'the greatest amount', 8, 'the greatest amount'),
      ('us', 'the speaker and others as object', 7, 'the speaker and others as object')
    ) AS t(name, translation, type_id, definition)
  LOOP
    SELECT w."Id"
    INTO v_word_id
    FROM "Words" w
    WHERE lower(w."Name") = lower(r.name)
      AND w."LanguageId" = v_english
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
        v_english,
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
  END LOOP;
END $$;

COMMIT;
