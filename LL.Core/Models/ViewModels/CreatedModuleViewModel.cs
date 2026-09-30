namespace LL.Core.Models.ViewModels;

public class CreatedModuleViewModel
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public int TypeId { get; set; }
    public bool Unlocked { get; set; }
    public List<WordViewModel> Words { get; set; } = [];
    public List<ExerciseViewModel> Exercises { get; set; } = [];
}
