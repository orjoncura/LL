namespace LL.Core.Models.ViewModels;

public class ProfileViewModel
{
    public string Email { get; set; } = string.Empty;
    
    public DateTimeViewModel DateCreated { get; set; } = null!;

    public int LanguageFromId { get; set; }

    public int LanguageToId { get; set; }

    public bool HasLanguagePair { get; set; }

    public ProfileViewModel()
    {
        
    }
    
    public ProfileViewModel(string email, DateTime dateCreated)
    {
        Email =  email;
        DateCreated = new DateTimeViewModel(dateCreated);
    }
}
