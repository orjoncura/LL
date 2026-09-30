namespace LL.Core.Models.Arguments;

public class CreateExercisesRequest
{
    public string CourseId { get; set; } = string.Empty;
    public List<string> Sentences { get; set; } = [];
    public List<string> Words { get; set; } = [];
    public int Part { get; set; }
    public bool IsLast { get; set; }
}
