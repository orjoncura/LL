using LL.FrontEndTesting.Infrastructure;
using LL.FrontEndTesting.Pages;

namespace LL.FrontEndTesting.Tests;

[Collection(FrontendCollection.Name)]
public class ModuleNavigatorPageTests : IClassFixture<BrowserFixture>
{
    private readonly ModuleNavigatorPage _page;

    public ModuleNavigatorPageTests(BrowserFixture browser)
    {
        _page = new ModuleNavigatorPage(browser);
    }

    [Fact]
    public void RedirectsAnonymousVisitorsToLogin()
    {
        _page.OpenAnonymous();

        _page.WaitForPath("/");
        Assert.True(_page.HasVisibleText("Welcome Back"));
    }

    [Fact]
    public void ShowsLearningPathWhenSignedIn()
    {
        _page.OpenSignedIn();

        Assert.Equal("Learning Path", _page.Heading("h1"));
    }
}
