using LL.FrontEndTesting.Infrastructure;
using LL.FrontEndTesting.Pages;

namespace LL.FrontEndTesting.Tests;

[Collection(FrontendCollection.Name)]
public class CourseListPageTests : IClassFixture<BrowserFixture>
{
    private readonly CourseListPage _page;

    public CourseListPageTests(BrowserFixture browser)
    {
        _page = new CourseListPage(browser);
    }

    [Fact]
    public void RedirectsAnonymousVisitorsToLogin()
    {
        _page.OpenAnonymous();

        _page.WaitForPath("/");
        Assert.True(_page.HasVisibleText("Welcome Back"));
    }

    [Fact]
    public void ShowsAvailableCoursesWhenSignedIn()
    {
        _page.OpenSignedIn();

        Assert.Equal("Available Courses", _page.Heading("h1"));
    }
}
