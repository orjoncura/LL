using LL.FrontEndTesting.Infrastructure;

namespace LL.FrontEndTesting.Pages;

public sealed class ModuleNavigatorPage : PageBase
{
    public ModuleNavigatorPage(BrowserFixture browser) : base(browser)
    {
    }

    public void OpenAnonymous() => OpenAnonymous("/Course/ModuleNavigator/1");

    public void OpenSignedIn() => OpenSignedIn("/Course/ModuleNavigator/1");
}
