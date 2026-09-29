using LL.FrontEndTesting.Infrastructure;

namespace LL.FrontEndTesting.Pages;

public sealed class MultiselectPage : PageBase
{
    public MultiselectPage(BrowserFixture browser) : base(browser)
    {
    }

    public void OpenAnonymous() => OpenAnonymous("/Course/Multiselect/1");

    public void OpenSignedIn() => OpenSignedIn("/Course/Multiselect/1");
}
