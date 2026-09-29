using LL.FrontEndTesting.Infrastructure;
using LL.FrontEndTesting.Pages;

namespace LL.FrontEndTesting.Tests;

[Collection(FrontendCollection.Name)]
public class WordsLearnedPageTests : IClassFixture<BrowserFixture>
{
    private readonly WordsLearnedPage _page;

    public WordsLearnedPageTests(BrowserFixture browser)
    {
        _page = new WordsLearnedPage(browser);
    }

    [Fact]
    public void RedirectsAnonymousVisitorsToLogin()
    {
        _page.OpenAnonymous();

        _page.WaitForPath("/");
        Assert.True(_page.HasVisibleText("Welcome Back"));
    }

    [Fact]
    public void ShowsVocabularyColumnsWhenSignedIn()
    {
        _page.OpenSignedIn();

        Assert.Equal("Vocabulary", _page.Heading("h1"));
        Assert.True(_page.HasHeader("Word"));
        Assert.True(_page.HasHeader("Translation"));
    }
}
