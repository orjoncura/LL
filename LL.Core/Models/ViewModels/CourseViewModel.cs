namespace LL.Core.Models.ViewModels;

public class CourseViewModel
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public int LanguageFromId { get; set; }
    public int LanguageToId { get; set; }
    public bool IsCompleted { get; set; }
    public bool HasModules { get; set; }
    /// <summary>Ready | InProgress | Failed</summary>
    public string Status { get; set; } = "Ready";
    public DateTime CreatedAt { get; set; }
    public DateTimeViewModel CreatedDate { get; set; } = null!;
    
    public bool IsValid => Id.Length > 0 && string.IsNullOrEmpty(Text) == false;
}
