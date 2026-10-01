namespace LL.Resources.Models;

public class UserLanguage
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public virtual User? User { get; set; }

    public int LanguageFromId { get; set; }
    public virtual Language? LanguageFrom { get; set; }

    public int LanguageToId { get; set; }
    public virtual Language? LanguageTo { get; set; }

    public bool IsActive { get; set; }

    public int CreatedById { get; set; }
    public virtual User? CreatedBy { get; set; }
    public DateTime CreatedDate { get; set; }
}
