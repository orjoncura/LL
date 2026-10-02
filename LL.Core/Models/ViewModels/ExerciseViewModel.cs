using LL.Core.Models.Short;

namespace LL.Core.Models.ViewModels;

public class ExerciseViewModel
{
    public string Original { get; set; } = string.Empty;
    public string Translated { get; set; } = string.Empty;
    public string Extra { get; set; } = string.Empty;
    
    public bool IsValid =>
        string.IsNullOrWhiteSpace(Original) == false
        && string.IsNullOrWhiteSpace(Translated) == false
        && string.IsNullOrWhiteSpace(Extra) == false;

    public ExerciseViewModel()
    {
        
    }
}
