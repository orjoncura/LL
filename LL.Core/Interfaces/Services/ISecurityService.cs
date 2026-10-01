using LL.Core.Models.Arguments;
using LL.Core.Models.ViewModels;

namespace LL.Core.Interfaces.Services;

public interface ISecurityService
{
    bool RegisterUser(NewUserModel model, string ip, string url);   
    bool CompleteUserRegistration(ConfirmationModel model);
    bool ResetPassword(string email, string ip, string url);
    bool CompletePasswordReset(ConfirmationModel model);
    ProfileViewModel GetProfileDetails(int userId);
    List<LanguageOptionViewModel> GetLanguages();
    List<UserLanguageViewModel> GetLanguagePairs(int userId);
    bool AddLanguagePair(int userId, int languageFromId, int languageToId);
    bool ActivateLanguagePair(int userId, int userLanguageId);
}

