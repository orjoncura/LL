namespace LL.Core.Models.ViewModels;

public class ModuleViewModel
{
    public string Id { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public int TypeId { get; set; }
    public bool Unlocked { get; set; }
    public bool Completed { get; set; }
}
