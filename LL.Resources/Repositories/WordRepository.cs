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
        
        var words = db.WordLinks
            .Include(w => w.Word)
            .Include(w => w.Word.WordMeanings)            
            .ThenInclude(w => w.WordDefinitions)
            .Include(w => w.Word.WordMeanings)
            .ThenInclude(w => w.Type)
            .Where(w => 
                names.Contains(w.Word.Name) 
                && w.Word.LanguageId == languageId 
                && !wordDifficulties.Contains(w.WordId)
                && w.IsActive).ToList()
            .Select(wl => DataFactory.Convert(encryptionService.Encrypt(wl.WordId), wl)).ToList();
        
        return words;
    }
    public List<WordViewModel> GetKeyWords(int languageId)
    {
        var words = db.WordLinks
            .Include(w => w.Word)
            .Include(w => w.Word.WordMeanings)            
            .ThenInclude(w => w.WordDefinitions)
            .Include(w => w.Word.WordMeanings)
            .ThenInclude(w => w.Type)
            .Where(w => w.Word.LanguageId == languageId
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
            var blob = new Blob()
            {
                Content = textToSpeechService.CreateAudio(name, (LanguageEnum)languageId)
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
        
        List<WordViewModel> words =
            (from courseWord in db.CourseWords
                join wordLink in db.WordLinks
               on courseWord.WordId equals wordLink.WordId
             where courseWord.ModuleId == moduleId 
                   && courseWord.IsActive
                   && courseWord.Module.IsActive
                   && wordLink.IsActive  
                   && wordLink.Word.IsActive 
                   && wordLink.Word.IsActive 
             select wordLink)
            .Include(w => w.Word.WordMeanings)
            .ThenInclude(w => w.WordDefinitions)
            .Include(w => w.Word.WordMeanings)
            .ThenInclude(w => w.Type)
            .ToList().Select(wl => DataFactory.Convert(encryptionService.Encrypt(wl.WordId), wl)).ToList();
        
        return words;
    }
    
    private Word? GetSingleByName(string name, int fromId) => 
        db.Words.FirstOrDefault(w => 
            w.Name.ToLower() == name.Trim().ToLower()
            & w.LanguageId == fromId);
    
}

