namespace LL.Core.Models.Arguments;

public class ConfirmationModel
{
    public string Password { get; set; }
    
    public string ConfirmPassword { get; set; }
    public string Email { get; set; }
    
    public string Token { get; set; }

    public int LanguageFromId { get; set; }

    public int LanguageToId { get; set; }
}