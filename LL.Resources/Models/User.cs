using LL.Core.Enums;

namespace LL.Resources.Models;

public class User 
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Salt { get; set; } = string.Empty;

    public int LanguageFromId { get; set; } = (int)LanguageEnum.Spanish;
    public virtual Language? LanguageFrom { get; set; }

    public int LanguageToId { get; set; } = (int)LanguageEnum.English;
    public virtual Language? LanguageTo { get; set; }

    public bool IsActive { get; set; }
    public DateTime CreatedDate { get; set; }
}


