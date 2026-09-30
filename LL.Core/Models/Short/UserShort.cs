namespace LL.Core.Models.Short;

public class UserShort
{
    public int Id { get; set; }
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public int LanguageFromId { get; set; }
    public int LanguageToId { get; set; }
    public DateTime CreatedDate { get; set; }
}