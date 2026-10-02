using System.Text.RegularExpressions;
using LL.Core.Enums;
using LL.Core.Factories;
using LL.Core.Helpers;
using LL.Core.Interfaces.Extensions;
using LL.Core.Interfaces.Repositories;
using LL.Core.Interfaces.Services;
using LL.Core.Model.DataTransferObjects;
using LL.Core.Models.Arguments;
using LL.Core.Models.Short;
using LL.Core.Models.ViewModels;

namespace LL.Core.Services;

public class CourseService(
    IUserRepository userRepository,
    ICourseRepository courseRepository,
    IModuleRepository moduleRepository,
    IWordRepository wordRepository,
    IWordMeaningRepository wordMeaningRepository,
    IWordDefinitionRepository wordDefinitionRepository,
    IWordLinkRepository wordLinkRepository,
    IExerciseRepository exerciseRepository,
    ICourseWordRepository courseWordRepository,
    ITranscriptionService transcriptionService,
    IAgentService agentService,
    IEncryptionService encryptionService,
    IAppMonitoringService appMonitoringService) : ICourseService
{
    public async Task<List<WordViewModel>> GetKeyWords(int languageId, int userId)
    {
        var existing = wordRepository.GetKeyWords(languageId);
        if (existing.Count > 0)
            return existing;

        var user = userRepository.GetById(userId);
        var knownLanguageId = user is { LanguageToId: > 0 }
            ? user.LanguageToId
            : (int)LanguageEnum.English;

        var response = await agentService.Run(PromptFactory.CreateMostUsedWordsPrompt(languageId, knownLanguageId));
        var extracted = string.IsNullOrWhiteSpace(response)
            ? []
            : JsonHelper.Extract<List<CourseWordsModel>>(response) ?? [];

        foreach (var courseWord in extracted.Where(word => word.IsValid).Take(100))
        {
            var word = wordRepository.Insert(courseWord.Word, languageId, userId, (int)ImportanceRatingEnum.High);
            var translation = knownLanguageId == languageId ? courseWord.Definition : courseWord.Translation;
            wordLinkRepository.Insert(word.Id, translation, languageId, knownLanguageId, userId);
        }

        return wordRepository.GetKeyWords(languageId);
    }

    public async Task<string?> CreateCourse(CourseRequestModel courseRequest, int userId)
    {
        var user = userRepository.GetById(userId);
        if (user is { LanguageFromId: > 0, LanguageToId: > 0 })
        {
            courseRequest.LanguageFromId = user.LanguageFromId;
            courseRequest.LanguageToId = user.LanguageToId;
        }

        if(!courseRequest.IsValid) 
            return null;

        // Always use a unique placeholder so a new course row is created immediately
        // (reusing URL/text would match an existing course and hide the in-progress item).
        int courseId = courseRepository.Insert(
            courseRequest.Title, 
            $"pending:{Guid.NewGuid()}",
            courseRequest.LanguageFromId, 
            courseRequest.LanguageToId, 
            userId);

        string htmlText = courseRequest.Text.Length > 0 
            ? courseRequest.Text 
            : await transcriptionService.TranscribeFromUrl(courseRequest.URL);
        
        //Strip HTML
        string plainText = Regex.Replace(htmlText, "<.*?>", string.Empty);
        if (!courseRepository.UpdateValue(courseId, plainText, userId))
            return null;
        
        return encryptionService.Encrypt(courseId);
    }

    public SentenceGroupsResponse? GetSentenceGroups(string courseId, int userId)
    {
        var course = courseRepository.GetByIdForUser(courseId, userId);
        if (course == null)
            return null;

        int id = encryptionService.Decrypt(courseId);
        List<SentenceGroupResult> sentenceGroupResults = ProcessText(course.Text ?? string.Empty);
        var words = sentenceGroupResults.SelectMany(group => group.Words).ToList();
        var dbWords = wordRepository.GetRangeByText(words, course.LanguageFromId, userId);
        wordRepository.ApplyTargetTranslations(dbWords, course.LanguageFromId, course.LanguageToId);
        var keyWords = CreateKeyWordModule(dbWords, id, userId);

        if (sentenceGroupResults.Count == 0)
            courseRepository.MarkCourseAsCompleted(id);

        return new SentenceGroupsResponse
        {
            KeyWords = keyWords,
            Groups = sentenceGroupResults
        };
    }

    public async Task<List<CreatedModuleViewModel>?> CreateModules(CreateModulesRequest request, int userId)
    {
        var course = courseRepository.GetByIdForUser(request.CourseId, userId);
        if (course == null)
            return null;

        int courseId = encryptionService.Decrypt(request.CourseId);
        int part = request.Part < 1 ? 1 : request.Part;
        string moduleTitleSuffix = ": Part " + part;
        request.Words ??= [];
        request.Sentences ??= [];
        var dbWords = wordRepository.GetRangeByText(request.Words, course.LanguageFromId, userId);
        wordRepository.ApplyTargetTranslations(dbWords, course.LanguageFromId, course.LanguageToId);

        var flashcards = await CreateFlashcardModule(
            courseId,
            request.Words,
            dbWords,
            moduleTitleSuffix,
            part * 2,
            course.LanguageFromId,
            course.LanguageToId,
            userId);

        var exercises = await CreateExerciseModule(
            courseId,
            request.Sentences,
            moduleTitleSuffix,
            part * 2 + 1,
            course.LanguageFromId,
            course.LanguageToId,
            userId);

        if (request.IsLast)
        {
            bool lessonModulesCreated = moduleRepository.ModuleCreated(courseId, (int)ModuleTypeEnum.Flashcards)
                || moduleRepository.ModuleCreated(courseId, (int)ModuleTypeEnum.Exercises);

            if (lessonModulesCreated)
                courseRepository.MarkCourseAsCompleted(courseId);
        }

        var modules = new List<CreatedModuleViewModel>();
        if (flashcards != null)
            modules.Add(flashcards);
        if (exercises != null)
            modules.Add(exercises);

        return modules;
    }
    
    private List<SentenceGroupResult> ProcessText(string plainText)
    {
        //Extract all unique words in order of first appearance
        var allWordsOrdered = Regex.Matches(plainText.ToLower(), @"\b[\w']+\b")
                                   .Select(m => m.Value)
                                   .ToList();

        var allUniqueWords = new List<string>();
        var seen = new HashSet<string>();
        foreach (var w in allWordsOrdered)
        {
            if (!seen.Contains(w))
            {
                seen.Add(w);
                allUniqueWords.Add(w);
            }
        }
        
        //Split into sentences
        var sentences = Regex.Split(plainText, @"(?<=[\.!\?])\s+")
                             .Where(s => !string.IsNullOrWhiteSpace(s))
                             .ToList();
        
        //Create groups
        var results = new List<SentenceGroupResult>();
        var usedWords = new HashSet<string>();
        var currentSentences = new List<string>();
        var currentWords = new HashSet<string>();

        foreach (var sentence in sentences)
        {
            //Extract unique words from this sentence that are not already used globally
            var sentenceWords = Regex.Matches(sentence.ToLower(), @"\b[\w']+\b")
                                     .Select(m => m.Value)
                                     .Where(w => !usedWords.Contains(w))
                                     .ToList();

            //Add sentence & words
            currentSentences.Add(sentence);
            foreach (var word in sentenceWords)
                currentWords.Add(word);

            //If we hit limits → save group
            if (currentSentences.Count >= 20 || currentWords.Count >= 50)
            {
                if (currentWords.Count >= 20) // only store if we have minimum words
                {
                    results.Add(new SentenceGroupResult
                    {
                        Sentences = new List<string>(currentSentences),
                        Words = currentWords.ToList()
                    });

                    // Mark words as used globally
                    foreach (var w in currentWords)
                        usedWords.Add(w);

                    // Reset for next group
                    currentSentences.Clear();
                    currentWords.Clear();
                }
            }
        }

        // Keep a short lesson, and anything left after the last full group.
        if (currentSentences.Count > 0)
        {
            results.Add(new SentenceGroupResult
            {
                Sentences = new List<string>(currentSentences),
                Words = currentWords.ToList()
            });

            foreach (var w in currentWords)
                usedWords.Add(w);
        }
        
        return results;
    }
    private CreatedModuleViewModel? CreateKeyWordModule(List<WordViewModel> wordViewModels, int courseId, int userId)
    {
        if (moduleRepository.ModuleCreated(courseId, (int)ModuleTypeEnum.Multiselect)) return null;
        
        //Create a multiselect module based on the high priority words in the database.
        var keywords = wordViewModels
            .Where(w => w.ImportanceRatingId == (int)ImportanceRatingEnum.High).ToList();

        if (keywords.Count <= 5)
            return null;

        int multiselectModuleId = moduleRepository.Insert(courseId, "Key Words", (int)ModuleTypeEnum.Multiselect, 1, true, userId);   
        keywords.ForEach(k => courseWordRepository.Insert(k.Id, multiselectModuleId, (int)ImportanceRatingEnum.High, userId));

        return new CreatedModuleViewModel
        {
            Id = encryptionService.Encrypt(multiselectModuleId),
            Title = "Key Words",
            TypeId = (int)ModuleTypeEnum.Multiselect,
            Unlocked = true,
            Words = keywords
        };
    }
    private async Task<CreatedModuleViewModel?> CreateFlashcardModule(int courseId, List<string> words, List<WordViewModel> dbWords, string moduleTitleSuffix, int sequence, int fromId, int toId, int userId)
    {
        try
        {
        var newWordNames = words.Where(n => dbWords.Any(w => w.Name == n) == false).ToList();
        var existingWords = dbWords
            .Where(w => words.Contains(w.Name) && w.ImportanceRatingId != (int)ImportanceRatingEnum.High)
            .ToList();

        var extractedModels = new List<CourseWordsModel>();
        if (newWordNames.Count > 0)
        {
            try
            {
                var formattedItems = string.Join(",", newWordNames);
                var prompt = PromptFactory.CreateCourseWordsPrompt(formattedItems, fromId, toId);
                var response = await agentService.Run(prompt);
                extractedModels = !string.IsNullOrEmpty(response)
                    ? JsonHelper.Extract<List<CourseWordsModel>>(response) ?? []
                    : [];
            }
            catch (Exception ex)
            {
                appMonitoringService.ExportError(ex, new Dictionary<string, object>
                {
                    ["courseId"] = courseId,
                    ["module"] = "Flashcards" + moduleTitleSuffix
                });
            }
        }

        var prepared = new List<(int WordId, int Importance, WordViewModel ViewModel)>();
        foreach (var courseWord in extractedModels.Where(word => word.IsValid))
        {
            try
            {
                var word = courseWord.Word ?? string.Empty;
                var translation = courseWord.Translation ?? string.Empty;
                var definition = courseWord.Definition ?? string.Empty;
                var partOfSpeech = courseWord.PartOfSpeech ?? string.Empty;

                WordShort wordShort = wordRepository.Insert(word, fromId, userId);
                wordLinkRepository.Insert(wordShort.Id, translation, fromId, toId, userId);

                MeaningShort meaning = new MeaningShort
                {
                    Definitions = new List<string>() { definition },
                    Type = partOfSpeech
                };

                if (wordMeaningRepository.GetByWordId(wordShort.Id) == null
                    && Enum.TryParse(meaning.Type, true, out WordTypeEnum parsedValue))
                {
                    int wordMeaningId = wordMeaningRepository.Insert(wordShort.Id, (int)parsedValue, userId);
                    meaning.Definitions.ForEach(d => wordDefinitionRepository.Insert(d, wordMeaningId, userId));
                }

                prepared.Add((wordShort.Id, courseWord.Importance, new WordViewModel(
                    encryptionService.Encrypt(wordShort.Id), wordShort, translation)
                {
                    ImportanceRatingId = courseWord.Importance,
                    Meanings = [meaning]
                }));
            }
            catch (Exception ex)
            {
                appMonitoringService.ExportError(ex, new Dictionary<string, object>
                {
                    ["courseId"] = courseId,
                    ["module"] = "Flashcards" + moduleTitleSuffix,
                    ["word"] = courseWord.Word ?? string.Empty
                });
            }
        }

        if (prepared.Count == 0 && existingWords.Count == 0)
            return null;

        string title = "Flashcards" + moduleTitleSuffix;
        int flashcardModuleId = moduleRepository.Insert(courseId, title, (int)ModuleTypeEnum.Flashcards, sequence, sequence == 2, userId);

        foreach (var item in prepared)
            courseWordRepository.Insert(item.WordId, flashcardModuleId, item.Importance, userId);

        existingWords.ForEach(w => courseWordRepository.Insert(w.Id, flashcardModuleId, (int)ImportanceRatingEnum.Medium, userId));
        var flashcardWords = prepared.Select(item => item.ViewModel).ToList();
        flashcardWords.AddRange(existingWords);

        return new CreatedModuleViewModel
        {
            Id = encryptionService.Encrypt(flashcardModuleId),
            Title = title,
            TypeId = (int)ModuleTypeEnum.Flashcards,
            Unlocked = sequence == 2,
            Words = flashcardWords
        };
        }
        catch (Exception ex)
        {
            appMonitoringService.ExportError(ex, new Dictionary<string, object>
            {
                ["courseId"] = courseId,
                ["module"] = "Flashcards" + moduleTitleSuffix
            });
            return null;
        }
    }
    private async Task<CreatedModuleViewModel?> CreateExerciseModule(int courseId, List<string> sentences, string moduleTitleSufix, int sequence, int fromId, int toId, int userId)
    {
        try
        {
        //Create the prompt and ask the agent to create a ExerciseViewModel for the new exercises.
        //Safely extract the list of ExerciseViewModel from JSON, that is returned by the agent.
        var formattedItems = string.Join("\n", sentences.Select(item =>$"{item}" ).ToList());
        string prompt = PromptFactory.CreateExercisesPrompt(formattedItems, fromId, toId);
        var response = await agentService.Run(prompt);
        var exercises = !string.IsNullOrEmpty(response) ? JsonHelper.Extract<List<ExerciseViewModel>>(response) : [];
        var validExercises = exercises?.Where(e => e.IsValid).ToList() ?? [];

        if (validExercises.Count == 0)
            return null;

        string title = "Exercises" + moduleTitleSufix;
        int exercisesModuleId = moduleRepository.Insert(courseId, title, (int)ModuleTypeEnum.Exercises, sequence, false, userId);
        exerciseRepository.InsertRange(exercisesModuleId, validExercises, userId);
        return new CreatedModuleViewModel
        {
            Id = encryptionService.Encrypt(exercisesModuleId),
            Title = title,
            TypeId = (int)ModuleTypeEnum.Exercises,
            Exercises = validExercises
        };
        }
        catch (Exception ex)
        {
            appMonitoringService.ExportError(ex, new Dictionary<string, object>
            {
                ["courseId"] = courseId,
                ["module"] = "Exercises" + moduleTitleSufix
            });
            return null;
        }
    }
}

