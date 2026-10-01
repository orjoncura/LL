using LL.Core.Enums;
using LL.Core.Factories;

namespace LL.Test.Factories;

public class PromptFactoryTest
{
    [Fact]
    public void CreateCourseWordsPrompt_ForAlbanianToEnglish_UsesAlbanianExample()
    {
        var prompt = PromptFactory.CreateCourseWordsPrompt(
            "besoj",
            (int)LanguageEnum.Albanian,
            (int)LanguageEnum.English);

        Assert.Contains("Albanian", prompt);
        Assert.Contains("English", prompt);
        Assert.Contains("besoj", prompt);
        Assert.Contains("I believe", prompt);
        Assert.DoesNotContain("oración", prompt);
        Assert.DoesNotContain("típicamente", prompt);
        Assert.DoesNotContain("su vida", prompt);
    }

    [Fact]
    public void CreateMissingTranslationsPrompt_ForEnglishToAlbanian_AsksForAlbanianText()
    {
        var prompt = PromptFactory.CreateMissingTranslationsPrompt(
            ["the", "be"],
            (int)LanguageEnum.English,
            (int)LanguageEnum.Albanian);

        Assert.Contains("English", prompt);
        Assert.Contains("Albanian", prompt);
        Assert.Contains("the", prompt);
        Assert.Contains("be", prompt);
        Assert.Contains("Translation", prompt);
    }

    [Fact]
    public void CreateExercisesPrompt_ForAlbanianToEnglish_KeepsSourceAndTarget()
    {
        var prompt = PromptFactory.CreateExercisesPrompt(
            "Unë besoj.",
            (int)LanguageEnum.Albanian,
            (int)LanguageEnum.English);

        Assert.Contains("Albanian", prompt);
        Assert.Contains("English", prompt);
        Assert.Contains("Unë besoj.", prompt);
        Assert.DoesNotContain("Spanish", prompt);
    }
}
