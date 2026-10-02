using LL.Core.Interfaces.Extensions;
using LL.Core.Interfaces.Repositories;
using LL.Core.Models.Arguments;
using LL.Core.Models.Short;
using LL.Resources.Contexts;
using LL.Resources.Factories;
using LL.Resources.Models;
using Microsoft.EntityFrameworkCore;

namespace LL.Resources.Repositories;

public class WordLinkRepository(AppDbContext db) : IWordLinkRepository
{
    public WordLinkShort GetById(int id)
    {
        WordLink? wordLink = db.WordLinks
            .Include(w => w.Word)
            .FirstOrDefault(w => w.Id == id && w.IsActive);

        if (wordLink?.Word == null)
            return new WordLinkShort();
        
        return new WordLinkShort()
        {
            Id = wordLink.Id,
            Source = DataFactory.Convert(wordLink.Word),
            Translation = wordLink.Value,
            LanguageId = wordLink.LanguageId
        };
    }
    
    public WordLinkShort Insert(int wordId, string translation, int fromId, int toId, int userId)
    {
        WordLink? wordLink = db.WordLinks
            .Include(w => w.Word)
            .FirstOrDefault(w => 
                w.WordId == wordId 
                && w.LanguageId == toId
                && w.Word!.LanguageId == fromId 
                && w.Word.IsActive
                && w.IsActive);

        if (wordLink == null)
        {
            wordLink = new WordLink()
            {
                WordId = wordId,
                Value = translation,
                LanguageId = toId,
                IsActive = true,
                CreatedById = userId,
                CreatedDate = DateTime.Now,
            };

            db.Add(wordLink);
            db.SaveChanges();
            wordLink.Word = db.Words.First(word => word.Id == wordId);
        }
        
        return new WordLinkShort()
        {
            Id = wordLink.Id,
            Source = DataFactory.Convert(wordLink.Word!),
            Translation = wordLink.Value,
            LanguageId = wordLink.LanguageId
        };
    }
    
}
