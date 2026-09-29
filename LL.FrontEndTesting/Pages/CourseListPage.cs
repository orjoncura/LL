using LL.FrontEndTesting.Infrastructure;

namespace LL.FrontEndTesting.Pages;

public sealed class CourseListPage : PageBase
{
    public CourseListPage(BrowserFixture browser) : base(browser)
    {
    }

    public void OpenAnonymous() => OpenAnonymous("/Course/CourseList");

    public void OpenSignedIn() => OpenSignedIn("/Course/CourseList");
}
