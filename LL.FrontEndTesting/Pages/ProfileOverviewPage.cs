using LL.FrontEndTesting.Infrastructure;

namespace LL.FrontEndTesting.Pages;

public sealed class ProfileOverviewPage : PageBase
{
    public ProfileOverviewPage(BrowserFixture browser) : base(browser)
    {
    }

    public void OpenAnonymous() => OpenAnonymous("/Profile/Overview");

    public void OpenSignedIn() => OpenSignedIn("/Profile/Overview");
}
