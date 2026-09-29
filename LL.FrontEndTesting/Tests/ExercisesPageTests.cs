using LL.FrontEndTesting.Infrastructure;
using LL.FrontEndTesting.Pages;

namespace LL.FrontEndTesting.Tests;

[Collection(FrontendCollection.Name)]
public class ExercisesPageTests : IClassFixture<BrowserFixture>
{
    private readonly ExercisesPage _page;

    public ExercisesPageTests(BrowserFixture browser)
    {
        _page = new ExercisesPage(browser);
    }

    [Fact]
    public void ShowsExercisePromptWhenSignedIn()
    {
        _page.OpenSignedIn();

        Assert.Equal("La tercera punta de un lugar al que llaman", _page.Heading("h1"));
    }

    [Fact]
    public void MovesWordToTheOtherRow()
    {
        _page.OpenSignedIn();
        _page.MoveWord("known");

        Assert.True(_page.WordIsAbsentFromRow("known", 0));
        Assert.True(_page.WordIsInRow("known", 1));
    }
}
