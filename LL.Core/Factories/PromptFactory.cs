using LL.Core.Enums;

namespace LL.Core.Factories
{
    public static class PromptFactory
    {
        public static string CreateExercisesPrompt(string text, int languageFromId, int languageToId)
        {
            string languageFrom = Enum.GetName(typeof(LanguageEnum), languageFromId) ?? string.Empty;
            string languageTo = Enum.GetName(typeof(LanguageEnum), languageToId) ?? string.Empty;

            string prompt = string.Format(@"
                The learner knows {1} and is learning {2}. Return a JSON file that contains each sentence and its translation into {2}.
                The source text may be written in another language. Rewrite Original into {1}. Do not leave Original in the source language unless that language is already {1}.
                Original must be written only in {1}. Translated and Extra must be written only in {2}. Do not use any other language.
                If a sentence is in a different language, explicit, or isn't understandable, ignore that sentence.
                Please make sure what you return is appropriate for kids.
                Also add extra words in {2}, in the same language as the translated statement.
                The extra words will be used in a multi select exercise to confuse the user.
                Ignore sentences that wouldn't be useful in a e-learning platform, like a greeting that only names a person.
                Most of the sentences with two/three words should be ignored because they are not useful for learning.
                All objects in the JSON need to contain all three items: Original, Translated, Extra
                Make sure none of them is empty.

                The JSON file should have the following format:
                [
                  {{
                    ""Original"": """",
                    ""Translated"": """",
                    ""Extra"": """"
                  }}
                ]

                Create the JSON based on the following source text. Original must be {1}, and Translated must be {2}: {0}", text, languageFrom, languageTo);

            return prompt;
        }

        public static string CreateCourseWordsPrompt(string text, int languageFromId, int languageToId)
        {
            string languageFrom = Enum.GetName(typeof(LanguageEnum), languageFromId) ?? string.Empty;
            string languageTo = Enum.GetName(typeof(LanguageEnum), languageToId) ?? string.Empty;
            var example = ExampleWord(languageFromId, languageToId);

            string prompt = string.Format
            (@"Create a JSON file from a list of {1} words. Each item needs the word, its translation into {2},
               a definition in {2}, its part of speech, and a ranking of how important the word is.
               Return only JSON.

               The source text may be written in another language. Rewrite each idea into {1}. Do not leave Word in the source language unless that language is already {1}.
               Word must always be written in {1}. Do not rewrite the word in another language.
               Translation and Definition must always be written in {2}. Do not use any other language.
               Do not translate a name of a person or an organization, and do not include special characters.
               If a phrase is made of words that can stand alone, split it into those words. Keep a phrase together only when splitting it changes the meaning.
               Translate each ranked word into {2} using the context it appears in.

               For ranking:

               Words critical to the main meaning of the sentence (e.g., nouns, verbs, key concepts) are ranked as '1'.
               Less important words (e.g., adverbs, prepositions) are ranked as '2'.
               Function words (e.g., articles, conjunctions) are ranked as '3'.

               Your response needs to always include JSON, even if it is empty, and every field needs a valid value.
               Review the JSON and make sure Translation is in {2}, not in {1} or any other language.
               Also make sure Definition and PartOfSpeech are included.
               The JSON must include Word, Translation, Definition, PartOfSpeech, and Importance.

               Follow this example for {1} to {2}. Copy the languages in the example, not the words:

               [
                 {{
                   ""Word"": ""{3}"",
                   ""Translation"": ""{4}"",
                   ""Definition"": ""{5}"",
                   ""PartOfSpeech"": ""verb"",
                   ""Importance"": 1
                 }}
               ]

               Create the JSON file from the source text below. Word must be {1}, and Translation must be {2}: {0}",
                text,
                languageFrom,
                languageTo,
                example.Word,
                example.Translation,
                example.Definition);

            return prompt;
        }

        public static string CreateMissingTranslationsPrompt(IReadOnlyList<string> words, int sourceLanguageId, int targetLanguageId)
        {
            string sourceLanguage = Enum.GetName(typeof(LanguageEnum), sourceLanguageId) ?? string.Empty;
            string targetLanguage = Enum.GetName(typeof(LanguageEnum), targetLanguageId) ?? string.Empty;
            var example = ExampleWord(sourceLanguageId, targetLanguageId);
            string list = string.Join("\n", words);

            return string.Format(@"Return only JSON. Each {0} word needs its meaning in {1}, the language the learner already knows.
Copy Word exactly. Translation must be written only in {1}. Keep each Translation paired with its own Word.
Use the word a child would say, not a dictionary definition. Keep a person's name unchanged.

Follow this example for {0} to {1}:
[
  {{
    ""Word"": ""{2}"",
    ""Translation"": ""{3}""
  }}
]

Words:
{4}", sourceLanguage, targetLanguage, example.Word, example.Translation, list);
        }

        public static string CreateMostUsedWordsPrompt(int languageId, int knownLanguageId)
        {
            string language = Enum.GetName(typeof(LanguageEnum), languageId) ?? string.Empty;
            string knownLanguage = Enum.GetName(typeof(LanguageEnum), knownLanguageId) ?? string.Empty;

            return string.Format(@"Return only JSON with the 100 most used words in {0}.
Do not include names, dialects, or phrases that only work as greetings to one person.
Word must be written only in {0}. Translation and Definition must be written only in {1}.
PartOfSpeech must be one of noun, verb, adjective, adverb, pronoun, preposition, conjunction, or interjection.
Importance is 1 for words that carry meaning, 2 for supporting words, and 3 for function words.

[
  {{
    ""Word"": """",
    ""Translation"": """",
    ""Definition"": """",
    ""PartOfSpeech"": ""noun"",
    ""Importance"": 1
  }}
]", language, knownLanguage);
        }

        private static (string Word, string Translation, string Definition) ExampleWord(int languageFromId, int languageToId)
        {
            if (languageFromId == (int)LanguageEnum.Albanian && languageToId == (int)LanguageEnum.English)
                return ("besoj", "I believe", "To accept something as true.");

            if (languageFromId == (int)LanguageEnum.Spanish && languageToId == (int)LanguageEnum.English)
                return ("creo", "I believe", "To accept something as true.");

            if (languageFromId == (int)LanguageEnum.English && languageToId == (int)LanguageEnum.Spanish)
                return ("believe", "creo", "Aceptar algo como verdad.");

            if (languageFromId == (int)LanguageEnum.English && languageToId == (int)LanguageEnum.Albanian)
                return ("believe", "besoj", "Të pranosh diçka si të vërtetë.");

            string languageTo = Enum.GetName(typeof(LanguageEnum), languageToId) ?? "the target language";
            return ("word", "translation", "A short definition in " + languageTo + ".");
        }
        public static string CreateDefinitionPrompt(string text)
        {
            string prompt = string.Format
            (@" Create a json based on the example below with the following format for the word: :'{0}'

              1. **Identify Parts of Speech**: Determine if the word has multiple parts of speech (e.g., noun, verb).

              2. **List Definitions**: For each part of speech, list definitions. Each definition should include:
                 - A ""definition"" field.
                 - Optional ""synonyms.""
                 - Optional ""antonyms.""
                 - Optional ""example.""

              3. **Include Synonyms and Antonyms**: At the top level of the JSON, include arrays for global synonyms and antonyms.

              4. **Format Properly**: Ensure proper JSON formatting with commas and brackets to avoid syntax errors.

              5. **Omission of Empty Fields**: If there are no synonyms or antonyms for a definition, use empty arrays instead of omitting the fields.

              6. **Validation**: After generating the JSON, validate it to ensure there are no syntax errors.
          
              Your response needs to always include a json even is empty.
  
                [
                  {{
                    ""partOfSpeech"": ""noun"",
                    ""definitions"": [
                      {{
                        ""definition"": ""A play, dance, or other entertainment."",
                        ""synonyms"": [],
                        ""antonyms"": []
                      }},
                      {{
                        ""definition"": ""An exhibition of items."",
                        ""synonyms"": [],
                        ""antonyms"": [],
                        ""example"": ""art show;  dog show""
                      }},
                      {{
                        ""definition"": ""A broadcast program/programme."",
                        ""synonyms"": [],
                        ""antonyms"": [],
                        ""example"": ""radio show;  television show""
                      }},
                      {{
                        ""definition"": ""A movie."",
                        ""synonyms"": [],
                        ""antonyms"": [],
                        ""example"": ""Let's catch a show.""
                      }},
                      {{
                        ""definition"": ""An agricultural show."",
                        ""synonyms"": [],
                        ""antonyms"": [],
                        ""example"": ""I'm taking the kids to the show on Tuesday.""
                      }},
                      {{
                        ""definition"": ""A project or presentation."",
                        ""synonyms"": [],
                        ""antonyms"": [],
                        ""example"": ""Let's get on with the show.   Let's get this show on the road.   They went on an international road show to sell the shares to investors.   It was Apple's usual dog and pony show.""
                      }},
                      {{
                        ""definition"": ""A demonstration."",
                        ""synonyms"": [],
                        ""antonyms"": [],
                        ""example"": ""show of force""
                      }},
                      {{
                        ""definition"": ""Mere display or pomp with no substance. (Usually seen in the phrases \""all show\"" and \""for show\"".)"",
                        ""synonyms"": [],
                        ""antonyms"": [],
                        ""example"": ""The dog sounds ferocious but it's all show.""
                      }},
                      {{
                        ""definition"": ""Outward appearance; wileful or deceptive appearance."",
                        ""synonyms"": [],
                        ""antonyms"": []
                      }},
                      {{
                        ""definition"": ""(with \""the\"") The major leagues."",
                        ""synonyms"": [],
                        ""antonyms"": [],
                        ""example"": ""He played AA ball for years, but never made it to the show.""
                      }},
                      {{
                        ""definition"": ""A pale blue flame at the top of a candle flame, indicating the presence of firedamp."",
                        ""synonyms"": [],
                        ""antonyms"": []
                      }},
                      {{
                        ""definition"": ""Pretence."",
                        ""synonyms"": [],
                        ""antonyms"": []
                      }},
                      {{
                        ""definition"": ""Sign, token, or indication."",
                        ""synonyms"": [],
                        ""antonyms"": []
                      }},
                      {{
                        ""definition"": ""Semblance; likeness; appearance."",
                        ""synonyms"": [],
                        ""antonyms"": []
                      }},
                      {{
                        ""definition"": ""Plausibility."",
                        ""synonyms"": [],
                        ""antonyms"": []
                      }},
                      {{
                        ""definition"": ""A discharge, from the vagina, of mucus streaked with blood, occurring a short time before labor."",
                        ""synonyms"": [],
                        ""antonyms"": []
                      }}
                    ],
                    ""synonyms"": [
                      ""big leagues"",
                      ""program(me)"",
                      ""demonstration"",
                      ""illustration"",
                      ""proof"",
                      ""exhibition"",
                      ""exposition"",
                      ""façade"",
                      ""front"",
                      ""superficiality""
                    ],
                    ""antonyms"": []
                  }},
                  {{
                    ""partOfSpeech"": ""verb"",
                    ""definitions"": [
                      {{
                        ""definition"": ""To display, to have somebody see (something)."",
                        ""synonyms"": [],
                        ""antonyms"": [],
                        ""example"": ""All he had to show for four years of attendance at college was a framed piece of paper.""
                      }},
                      {{
                        ""definition"": ""To bestow; to confer."",
                        ""synonyms"": [],
                        ""antonyms"": []
                      }},
                      {{
                        ""definition"": ""To indicate (a fact) to be true; to demonstrate."",
                        ""synonyms"": [],
                        ""antonyms"": []
                      }},
                      {{
                        ""definition"": ""To guide or escort."",
                        ""synonyms"": [],
                        ""antonyms"": [],
                        ""example"": ""Could you please show him on his way. He has overstayed his welcome.""
                      }},
                      {{
                        ""definition"": ""To be visible; to be seen; to appear."",
                        ""synonyms"": [],
                        ""antonyms"": [],
                        ""example"": ""At length, his gloom showed.""
                      }},
                      {{
                        ""definition"": ""To put in an appearance; show up."",
                        ""synonyms"": [],
                        ""antonyms"": [],
                        ""example"": ""We waited for an hour, but they never showed.""
                      }},
                      {{
                        ""definition"": ""To have an enlarged belly and thus be recognizable as pregnant."",
                        ""synonyms"": [],
                        ""antonyms"": []
                      }},
                      {{
                        ""definition"": ""(racing) To finish third, especially of horses or dogs."",
                        ""synonyms"": [],
                        ""antonyms"": [],
                        ""example"": ""In the third race: Aces Up won, paying eight dollars; Blarney Stone placed, paying three dollars; and Cinnamon showed, paying five dollars.""
                      }},
                      {{
                        ""definition"": ""To have a certain appearance, such as well or ill, fit or unfit; to become or suit; to appear."",
                        ""synonyms"": [],
                        ""antonyms"": []
                      }}
                    ],
                    ""synonyms"": [
                      ""display"",
                      ""exhibit"",
                      ""indicate"",
                      ""point out"",
                      ""reveal"",
                      ""demonstrate"",
                      ""prove"",
                      ""arrive"",
                      ""show up""
                    ],
                    ""antonyms"": [
                      ""conceal"",
                      ""cover up"",
                      ""hide"",
                      ""disprove"",
                      ""refute""
                    ]
                  }}
                    ]", text);

            return prompt;
        }
    }
}
