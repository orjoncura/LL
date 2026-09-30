using LL.Core.Models.ViewModels;

namespace LL.Core.Model.DataTransferObjects;

public class CreateExercisesResponse
{
    public CreatedModuleViewModel? Flashcards { get; set; }
    public CreatedModuleViewModel? Exercises { get; set; }
}
