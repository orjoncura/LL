using LL.Core.Enums;

namespace LL.Resources.Models;

public class UserLog 
{
    public long Id { get; set; }

    public int UserId { get; set; }
    public virtual User? User { get; set; }
    
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Salt { get; set; } = string.Empty;

    public int LanguageFromId { get; set; } = (int)LanguageEnum.Spanish;
    public virtual Language? LanguageFrom { get; set; }

    public int LanguageToId { get; set; } = (int)LanguageEnum.English;
    public virtual Language? LanguageTo { get; set; }

    public bool IsActive { get; set; }

    public int CreatedById { get; set; }
    public virtual User? CreatedBy { get; set; }
    public DateTime CreatedDate { get; set; }
}

