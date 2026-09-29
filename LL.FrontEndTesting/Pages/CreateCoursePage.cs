using LL.FrontEndTesting.Infrastructure;

namespace LL.FrontEndTesting.Pages;

public sealed class CreateCoursePage : PageBase
{
    public CreateCoursePage(BrowserFixture browser) : base(browser)
    {
    }

    public void OpenAnonymous() => OpenAnonymous("/Course/Create");

    public void OpenSignedIn() => OpenSignedIn("/Course/Create");
}
