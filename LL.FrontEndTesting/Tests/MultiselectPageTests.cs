using LL.FrontEndTesting.Infrastructure;
using LL.FrontEndTesting.Pages;

namespace LL.FrontEndTesting.Tests;

[Collection(FrontendCollection.Name)]
public class MultiselectPageTests : IClassFixture<BrowserFixture>
{
    private readonly MultiselectPage _page;

    public MultiselectPageTests(BrowserFixture browser)
    {
        _page = new MultiselectPage(browser);
    }

    [Fact]
    public void RedirectsAnonymousVisitorsToLogin()
    {
        _page.OpenAnonymous();

        _page.WaitForPath("/");
        Assert.True(_page.HasVisibleText("Welcome Back"));
    }

    [Fact]
    public void KeepsSignedInVisitorsOnThePage()
    {
        _page.OpenSignedIn();

        _page.WaitForStablePath("/Course/Multiselect/1");
        Assert.True(_page.HasLink("Fluente"));
    }
}
