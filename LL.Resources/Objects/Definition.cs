namespace LL.Extensions.Models;

public class Definition
{
    public string definition { get; set; } = string.Empty;
    public List<string> synonyms { get; set; } = [];
    public List<string> antonyms { get; set; } = [];
    public string example { get; set; } = string.Empty;
}
