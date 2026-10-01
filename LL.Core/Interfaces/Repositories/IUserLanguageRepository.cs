using LL.Core.Models.ViewModels;

namespace LL.Core.Interfaces.Repositories;

public interface IUserLanguageRepository
{
    List<UserLanguageViewModel> GetByUserId(int userId);
    bool Add(int userId, int languageFromId, int languageToId, int createdById);
    bool Activate(int userId, int userLanguageId, int createdById);
}
