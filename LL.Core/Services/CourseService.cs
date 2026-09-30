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
        var keyWords = CreateKeyWordModule(dbWords, id, userId);

        if (sentenceGroupResults.Count == 0)
            courseRepository.MarkCourseAsCompleted(id);

        return new SentenceGroupsResponse
        {
            KeyWords = keyWords,
            Groups = sentenceGroupResults
        };
    }

    public async Task<CreateExercisesResponse?> CreateExercises(CreateExercisesRequest request, int userId)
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

        return new CreateExercisesResponse
        {
            Flashcards = flashcards,
            Exercises = exercises
        };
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
        var formattedItems = string.Join(",", words.Where(n => dbWords.Any(w => w.Name == n) == false)
            .Select(item => $"{item}").ToList());
        
        //Create the prompt and ask the agent to create a CourseWordsModel for the new words.
        //Safely extract the list of CourseWordsModel from JSON, that is returned by the agent.
        var prompt = PromptFactory.CreateCourseWordsPrompt(formattedItems, fromId, toId);
        var response = await agentService.Run(prompt);
        var extractedModels = !string.IsNullOrEmpty(response) ? JsonHelper.Extract<List<CourseWordsModel>>(response) ?? [] : [];
        var flashcardWords = new List<WordViewModel>();
        
        string title = "Flashcards" + moduleTitleSuffix;
        int flashcardModuleId = moduleRepository.Insert(courseId, title, (int)ModuleTypeEnum.Flashcards, sequence, sequence == 2, userId);

        foreach (var courseWord in extractedModels)
        {
            WordShort wordShort = wordRepository.Insert(courseWord.Word, fromId, userId);

            courseWordRepository.Insert(wordShort.Id, flashcardModuleId, courseWord.Importance, userId);
            wordLinkRepository.Insert(wordShort.Id, courseWord.Translation, fromId, toId, userId);

            MeaningShort meaning = new MeaningShort
            {
                Definitions = new List<string>()
                {
                    courseWord.Definition
                },
                Type = courseWord.PartOfSpeech
            };

            flashcardWords.Add(new WordViewModel(encryptionService.Encrypt(wordShort.Id), wordShort, courseWord.Translation)
            {
                ImportanceRatingId = courseWord.Importance,
                Meanings = [meaning]
            });

            if (wordMeaningRepository.GetByWordId(wordShort.Id) == null)
            {
                // `true` for case-insensitive parsing
                if (!Enum.TryParse(meaning.Type, true, out WordTypeEnum parsedValue)) 
                    continue;

                int wordMeaningId = wordMeaningRepository
                    .Insert(wordShort.Id, (int)parsedValue, userId);

                meaning.Definitions.ForEach(d => wordDefinitionRepository.Insert(d, wordMeaningId, userId));
            }
        }
        
        //Create a course words model for the remaining words, we will skip the keywords because they were inserted earlier.
        var existingWords = dbWords
            .Where(w => words.Contains(w.Name) && w.ImportanceRatingId != (int)ImportanceRatingEnum.High)
            .ToList();
        existingWords.ForEach(w => courseWordRepository.Insert(w.Id, flashcardModuleId, (int)ImportanceRatingEnum.Medium, userId));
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

