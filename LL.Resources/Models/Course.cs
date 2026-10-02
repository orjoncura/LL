namespace LL.Resources.Models;

public class Course
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    
    public int LanguageFromId { get; set; }
    public virtual Language? LanguageFrom { get; set; }

    public int LanguageToId { get; set; }
    public virtual Language? LanguageTo { get; set; }
    
    public bool IsCompleted { get; set; }
    public bool IsActive { get; set; }

    public int CreatedById { get; set; }
    public virtual User? CreatedBy { get; set; }
    public DateTime CreatedDate { get; set; }    
    
    public int? UpdatedById { get; set; }
    public virtual User? UpdatedBy { get; set; }
    public DateTime? UpdatedDate { get; set; }
}
