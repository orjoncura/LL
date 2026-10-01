namespace LL.Core.Models.Arguments;

public class WordTranslationModel
{
    public string Word { get; set; } = string.Empty;
    public string Translation { get; set; } = string.Empty;

    public bool IsValid =>
        string.IsNullOrWhiteSpace(Word) == false
        && string.IsNullOrWhiteSpace(Translation) == false;
}
