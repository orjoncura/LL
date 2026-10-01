using LL.Core.Enums;
using LL.Core.Interfaces.Repositories;
using LL.Core.Models.ViewModels;
using LL.Resources.Contexts;
using LL.Resources.Models;

namespace LL.Resources.Repositories;

public class UserLanguageRepository(AppDbContext db) : IUserLanguageRepository
{
    public List<UserLanguageViewModel> GetByUserId(int userId) =>
        db.UserLanguages
            .Where(pair => pair.UserId == userId)
            .OrderByDescending(pair => pair.IsActive)
            .ThenByDescending(pair => pair.CreatedDate)
            .ToList()
            .Select(ToViewModel)
            .ToList();

    public bool Add(int userId, int languageFromId, int languageToId, int createdById)
    {
        if (!IsValidPair(languageFromId, languageToId))
            return false;

        var existing = db.UserLanguages.FirstOrDefault(pair =>
            pair.UserId == userId
            && pair.LanguageFromId == languageFromId
            && pair.LanguageToId == languageToId);

        if (existing != null)
            return Activate(userId, existing.Id, createdById);

        DeactivateActive(userId);

        var pair = new UserLanguage
        {
            UserId = userId,
            LanguageFromId = languageFromId,
            LanguageToId = languageToId,
            IsActive = true,
            CreatedById = createdById,
            CreatedDate = DateTime.Now
        };

        db.Add(pair);
        db.SaveChanges();
        AddLog(pair, createdById);
        return true;
    }

    public bool Activate(int userId, int userLanguageId, int createdById)
    {
        var pair = db.UserLanguages.FirstOrDefault(item => item.Id == userLanguageId && item.UserId == userId);
        if (pair == null || !IsValidPair(pair.LanguageFromId, pair.LanguageToId))
            return false;

        if (pair.IsActive)
            return true;

        DeactivateActive(userId);
        pair.IsActive = true;
        db.Update(pair);
        db.SaveChanges();
        AddLog(pair, createdById);
        return true;
    }

    private void DeactivateActive(int userId)
    {
        var active = db.UserLanguages.Where(pair => pair.UserId == userId && pair.IsActive).ToList();
        foreach (var pair in active)
            pair.IsActive = false;

        if (active.Count > 0)
            db.SaveChanges();
    }

    private void AddLog(UserLanguage pair, int createdById)
    {
        db.Add(new UserLanguageLog
        {
            UserLanguageId = pair.Id,
            UserId = pair.UserId,
            LanguageFromId = pair.LanguageFromId,
            LanguageToId = pair.LanguageToId,
            IsActive = pair.IsActive,
            CreatedById = createdById,
            CreatedDate = DateTime.Now
        });
        db.SaveChanges();
    }

    private static bool IsValidPair(int languageFromId, int languageToId) =>
        languageFromId != languageToId
        && Enum.IsDefined(typeof(LanguageEnum), languageFromId)
        && Enum.IsDefined(typeof(LanguageEnum), languageToId);

    private static UserLanguageViewModel ToViewModel(UserLanguage pair) =>
        new()
        {
            Id = pair.Id,
            LanguageFromId = pair.LanguageFromId,
            LanguageFrom = Enum.GetName(typeof(LanguageEnum), pair.LanguageFromId) ?? string.Empty,
            LanguageToId = pair.LanguageToId,
            LanguageTo = Enum.GetName(typeof(LanguageEnum), pair.LanguageToId) ?? string.Empty,
            IsActive = pair.IsActive,
            CreatedDate = pair.CreatedDate
        };
}
