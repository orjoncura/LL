using LL.Core.Helpers;
using LL.Core.Constants;
using LL.Core.Factories;
using LL.Core.Interfaces.Repositories;
using LL.Core.Interfaces.Services;
using LL.Core.Models.Arguments;
using LL.Core.Models.Short;
using LL.Core.Enums;
using LL.Core.Models.ViewModels;

namespace LL.Core.Services;

public class SecurityService(
    IUserRepository userRepository,
    IUserLanguageRepository userLanguageRepository,
    IMessageRepository messageRepository, 
    INewUserRequestRepository newUserRequestRepository, 
    IResetPasswordRequestRepository resetPasswordRequestRepository) : ISecurityService
{
    public bool RegisterUser(NewUserModel model, string ip, string url)
    {
        model.Email = model.Email.ToLower().Trim();
        model.ConfirmEmail = model.ConfirmEmail.ToLower().Trim();
        
        //Check if the email is in a valid format also check if both emails are the same.
        if (!TextHelper.IsValidEmail(model.Email) || !TextHelper.IsValidEmail(model.ConfirmEmail) || model.Email != model.ConfirmEmail)
            return false;
        
        if(userRepository.GetByEmail(model.Email) != null)            
            return false;
        
        if (newUserRequestRepository.HasReachedLimit(model.Email, DateTime.Now, Settings.AttemptsLimit))
            return false;

        string token = newUserRequestRepository.Insert(model.Email, ip, (int)UserEnum.Admin);

        if (string.IsNullOrWhiteSpace(token))
            return false;
        
        return messageRepository.Insert(
                   model.Email, 
                   "Confirm Your Email Address",
                   SecurityMessagesFactory.CreateNewUser(url, token, model.Email),
                   (int)UserEnum.Admin) > 0;
    }
    public bool CompleteUserRegistration(ConfirmationModel model)
    {
        string? email = newUserRequestRepository.GetEmailByToken(model.Token);
        
        if(string.IsNullOrWhiteSpace(email))
            return false;

        if(userRepository.GetByEmail(email) != null)
            return false;
        
        if (!TextHelper.IsPasswordValid(model.Password) || model.Password != model.ConfirmPassword)
            return false;
        
        if(!TextHelper.IsValidEmail(model.Email) || model.Email != email)
            return false;
            
        return userRepository.Insert(email, model.Password, (int)UserEnum.Admin) > 0;
    }
    public bool ResetPassword(string email, string ip, string url)
    {
        email = email.ToLower().Trim();
        
        //Check if the email is in a valid format also check if both emails are the same.
        if (!TextHelper.IsValidEmail(email))
            return false;
        
        UserShort? user = userRepository.GetByEmail(email);

        if (user is null)
            return false;
        
        if (resetPasswordRequestRepository.HasReachedLimit(user.Id, DateTime.Now, Settings.AttemptsLimit))
            return false;
        
        string token = resetPasswordRequestRepository.Insert(user.Id, ip);

        if (string.IsNullOrWhiteSpace(token))
            return false;
        
        return messageRepository.Insert(
                   email, 
                   "Reset Your Password",
                   SecurityMessagesFactory.ResetPassword(url, token, user.Email),
                   user.Id) > 0;
    }
    public bool CompletePasswordReset(ConfirmationModel model)
    {        
        int userId = resetPasswordRequestRepository.GetUserIdByToken(model.Token);
        
        if(userId == 0)
            return false;
        
        if (!TextHelper.IsPasswordValid(model.Password) || model.Password != model.ConfirmPassword)
            return false;
        
        if(!TextHelper.IsValidEmail(model.Email) || model.Email != userRepository.GetById(userId)?.Email)
            return false;
        
        return userRepository.UpdatePassword(userId, model.Password, userId);
    }

    public ProfileViewModel GetProfileDetails(int userId)
    {
        var user = userRepository.GetById(userId);
        
        if (user is null) 
            return new ProfileViewModel();
        
        return new ProfileViewModel(user.Email, user.CreatedDate)
        {
            LanguageFromId = user.LanguageFromId,
            LanguageToId = user.LanguageToId,
            HasLanguagePair = user.LanguageFromId > 0 && user.LanguageToId > 0
        };
    }

    public List<LanguageOptionViewModel> GetLanguages() =>
        Enum.GetValues(typeof(LanguageEnum))
            .Cast<LanguageEnum>()
            .Select(language => new LanguageOptionViewModel
            {
                Id = (int)language,
                Name = language.ToString()
            })
            .OrderBy(language => language.Name)
            .ToList();

    public List<UserLanguageViewModel> GetLanguagePairs(int userId) =>
        userLanguageRepository.GetByUserId(userId);

    public bool AddLanguagePair(int userId, int languageFromId, int languageToId) =>
        userLanguageRepository.Add(userId, languageFromId, languageToId, userId);

    public bool ActivateLanguagePair(int userId, int userLanguageId) =>
        userLanguageRepository.Activate(userId, userLanguageId, userId);
}

