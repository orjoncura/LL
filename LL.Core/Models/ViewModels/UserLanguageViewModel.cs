namespace LL.Core.Models.ViewModels;

public class LanguageOptionViewModel
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class UserLanguageViewModel
{
    public int Id { get; set; }
    public int LanguageFromId { get; set; }
    public string LanguageFrom { get; set; } = string.Empty;
    public int LanguageToId { get; set; }
    public string LanguageTo { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public DateTime CreatedDate { get; set; }
}
