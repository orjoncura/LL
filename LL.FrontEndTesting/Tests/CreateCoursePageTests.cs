using LL.FrontEndTesting.Infrastructure;
using LL.FrontEndTesting.Pages;

namespace LL.FrontEndTesting.Tests;

[Collection(FrontendCollection.Name)]
public class CreateCoursePageTests : IClassFixture<BrowserFixture>
{
    private readonly CreateCoursePage _page;

    public CreateCoursePageTests(BrowserFixture browser)
    {
        _page = new CreateCoursePage(browser);
    }

    [Fact]
    public void RedirectsAnonymousVisitorsToLogin()
    {
        _page.OpenAnonymous();

        _page.WaitForPath("/");
        Assert.True(_page.HasVisibleText("Welcome Back"));
    }

    [Fact]
    public void ShowsCreatePromptWhenSignedIn()
    {
        _page.OpenSignedIn();

        Assert.Equal("How can I help you today?", _page.Heading("h1"));
        Assert.True(_page.HasLink("Fluente"));
    }
}
