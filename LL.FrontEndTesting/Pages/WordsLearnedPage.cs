using OpenQA.Selenium;
using LL.FrontEndTesting.Infrastructure;

namespace LL.FrontEndTesting.Pages;

public sealed class WordsLearnedPage : PageBase
{
    public WordsLearnedPage(BrowserFixture browser) : base(browser)
    {
    }

    public void OpenAnonymous() => OpenAnonymous("/Profile/WordsLearned/3");

    public void OpenSignedIn() => OpenSignedIn("/Profile/WordsLearned/3");

    public bool HasHeader(string name) =>
        Wait.Until(d => d.FindElements(By.CssSelector(".grid-header div"))
            .Any(element => element.Displayed && element.Text.Trim() == name));
}
