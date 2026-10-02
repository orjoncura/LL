using LL.Core.Enums;
using LL.Core.Interfaces.Extensions;
using LL.Resources.Contexts;
using LL.Core.Interfaces.Repositories;
using LL.Core.Models.Short;
using LL.Core.Models.ViewModels;
using LL.Resources.Factories;
using LL.Resources.Models;
using Microsoft.EntityFrameworkCore;

namespace LL.Resources.Repositories;
public class WordRepository(AppDbContext db,
    ITextToSpeechService textToSpeechService,
    IEncryptionService encryptionService) : IWordRepository
{
    
    public List<WordViewModel> GetRangeByText(List<string> names, int languageId, int userId)
    {        
        //Exclude words that have been marked as "Easy" by the user
        var wordDifficulties = 
            db.WordDifficulties
                .Where(w => 
                    w.UserId == userId 
                    && w.DifficultyId == (int)ImportanceRatingEnum.Low 
                    && w.IsActive).Select(w => w.WordId).ToList();
        
        var preferredLanguageId = db.UserLanguages
            .Where(pair => pair.UserId == userId && pair.IsActive)
            .Select(pair => pair.LanguageToId)
            .FirstOrDefault();

        var links = db.WordLinks
            .Include(w => w.Word)
            .Include(w => w.Word!.WordMeanings)            
            .ThenInclude(w => w.WordDefinitions)
            .Include(w => w.Word!.WordMeanings)
            .ThenInclude(w => w.Type)
            .Where(w => 
                names.Contains(w.Word!.Name) 
                && w.Word.LanguageId == languageId 
                && !wordDifficulties.Contains(w.WordId)
                && w.IsActive).ToList();

        return PreferTranslation(links, preferredLanguageId)
            .Select(wl => DataFactory.Convert(encryptionService.Encrypt(wl.WordId), wl)).ToList();
    }

    private static List<WordLink> PreferTranslation(List<WordLink> links, int preferredLanguageId) =>
        links
            .GroupBy(link => link.WordId)
            .Select(group => group.FirstOrDefault(link => link.LanguageId == preferredLanguageId) ?? group.First())
            .ToList();

    public void ApplyTargetTranslations(List<WordViewModel> words, int sourceLanguageId, int targetLanguageId)
    {
        if (words.Count == 0 || sourceLanguageId == targetLanguageId || targetLanguageId <= 0)
            return;

        var bySourceGloss = TargetWordsBySourceGloss(sourceLanguageId, targetLanguageId);

        foreach (var word in words)
        {
            var key = word.Name.Trim().ToLowerInvariant();
            if (bySourceGloss.TryGetValue(key, out var targetWord))
                word.Translation = targetWord;
            else if (TranslationMatchesDefinition(word))
                word.Translation = string.Empty;
        }
    }

    private Dictionary<string, string> TargetWordsBySourceGloss(int sourceLanguageId, int targetLanguageId)
    {
        var links = db.WordLinks
            .AsNoTracking()
            .Where(wl => wl.IsActive
                && wl.LanguageId == sourceLanguageId
                && wl.Word!.IsActive
                && wl.Word.LanguageId == targetLanguageId)
            .Select(wl => new { wl.Value, wl.Word!.Name })
            .ToList();

        var bySourceGloss = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        foreach (var link in links)
        {
            foreach (var gloss in link.Value.Split('/', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            {
                if (gloss.Length == 0 || bySourceGloss.ContainsKey(gloss))
                    continue;

                bySourceGloss[gloss] = link.Name;
            }
        }

        return bySourceGloss;
    }

    private static bool TranslationMatchesDefinition(WordViewModel word)
    {
        if (string.IsNullOrWhiteSpace(word.Translation) || word.Meanings == null)
            return false;

        return word.Meanings.Any(meaning =>
            meaning.Definitions.Any(definition =>
                string.Equals(definition, word.Translation, StringComparison.OrdinalIgnoreCase)));
    }

    public List<WordViewModel> GetKeyWords(int languageId)
    {
        var words = db.WordLinks
            .Include(w => w.Word)
            .Include(w => w.Word!.WordMeanings)            
            .ThenInclude(w => w.WordDefinitions)
            .Include(w => w.Word!.WordMeanings)
            .ThenInclude(w => w.Type)
            .Where(w => w.Word!.LanguageId == languageId
                && (w.Word.ImportanceRatingId == (int)ImportanceRatingEnum.Medium 
                    || w.Word.ImportanceRatingId == (int)ImportanceRatingEnum.High)
                && w.IsActive).ToList()
            .Select(wl => DataFactory.Convert(encryptionService.Encrypt(wl.WordId), wl)).ToList();
        
        return words;
    }
    public MemoryStream? GetFileStreamById(string wordId)
    {
        var word = db.Words
            .Include(word => word.Blob)
            .FirstOrDefault(w => w.Id == encryptionService.Decrypt(wordId));

        if (word?.Blob?.Content == null || word.Blob.Content.Length == 0)
            return null;

        return new MemoryStream(word.Blob.Content);
    }
    
    public WordShort Insert(string name, int languageId, int userId, int rating = (int)ImportanceRatingEnum.Medium)
    {
        Word? word = GetSingleByName(name, languageId);
        
        if (word == null)
        {
            byte[] audio = [];
            try
            {
                audio = textToSpeechService.CreateAudio(name, (LanguageEnum)languageId) ?? [];
            }
            catch
            {
                // Pronunciation audio is optional. A speech-service failure should still save the word.
                audio = [];
            }

            var blob = new Blob()
            {
                Content = audio
            };
            
            db.Add(blob);
            db.SaveChanges();
            
            word = new Word
            { 
                Name = name.Trim().ToLower(),
                BlobId = blob.Id,
                LanguageId = languageId,
                ImportanceRatingId = rating,
                IsActive = true,
                CreatedById = userId,
                CreatedDate = DateTime.Now,
            };

            db.Add(word);
            db.SaveChanges();
        }
        
        return  DataFactory.Convert(word);
    }
    
    public List<WordViewModel> GetByModuleId(string id)
    {
        int moduleId = encryptionService.Decrypt(id);
        
        var languages = (
            from module in db.Modules.AsNoTracking()
            join course in db.Courses.AsNoTracking() on module.CourseId equals course.Id
            where module.Id == moduleId
            select new { course.LanguageFromId, course.LanguageToId }
        ).FirstOrDefault();

        var links =
            (from courseWord in db.CourseWords
                join wordLink in db.WordLinks
               on courseWord.WordId equals wordLink.WordId
             where courseWord.ModuleId == moduleId 
                   && courseWord.IsActive
                   && courseWord.Module!.IsActive
                   && wordLink.IsActive  
                   && wordLink.Word!.IsActive 
                   && wordLink.Word.IsActive 
             select wordLink)
            .Include(w => w.Word!.WordMeanings)
            .ThenInclude(w => w.WordDefinitions)
            .Include(w => w.Word!.WordMeanings)
            .ThenInclude(w => w.Type)
            .ToList();

        List<WordViewModel> words = PreferTranslation(links, languages?.LanguageToId ?? 0)
            .Select(wl => DataFactory.Convert(encryptionService.Encrypt(wl.WordId), wl)).ToList();

        if (languages != null)
            ApplyTargetTranslations(words, languages.LanguageFromId, languages.LanguageToId);
        
        return words;
    }
    
    private Word? GetSingleByName(string name, int fromId) => 
        db.Words.FirstOrDefault(w => 
            w.Name.ToLower() == name.Trim().ToLower()
            & w.LanguageId == fromId);
    
}

