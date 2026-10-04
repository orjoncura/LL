namespace LL.Core.Models.ViewModels;

public class CoursesPageViewModel
{
    public List<CourseViewModel> Courses { get; set; } = [];
    public int TotalCount { get; set; }
    public bool HasMore { get; set; }
}
