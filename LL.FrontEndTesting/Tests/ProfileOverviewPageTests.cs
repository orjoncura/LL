using LL.FrontEndTesting.Infrastructure;
using LL.FrontEndTesting.Pages;

namespace LL.FrontEndTesting.Tests;

[Collection(FrontendCollection.Name)]
public class ProfileOverviewPageTests : IClassFixture<BrowserFixture>
{
    private readonly ProfileOverviewPage _page;

    public ProfileOverviewPageTests(BrowserFixture browser)
    {
        _page = new ProfileOverviewPage(browser);
    }

    [Fact]
    public void RedirectsAnonymousVisitorsToLogin()
    {
        _page.OpenAnonymous();

        _page.WaitForPath("/");
        Assert.True(_page.HasVisibleText("Welcome Back"));
    }

    [Fact]
    public void ShowsResetPasswordAndWordLinksWhenSignedIn()
    {
        _page.OpenSignedIn();

        Assert.True(_page.HasButton("Reset Password"));
        Assert.True(_page.HasPartialLink("Easy words learned"));
        Assert.True(_page.HasPartialLink("Medium words learned"));
        Assert.True(_page.HasPartialLink("Hard words learned"));
    }
}
