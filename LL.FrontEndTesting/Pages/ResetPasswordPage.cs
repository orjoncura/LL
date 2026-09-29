using OpenQA.Selenium;
using LL.FrontEndTesting.Infrastructure;

namespace LL.FrontEndTesting.Pages;

public sealed class ResetPasswordPage : PageBase
{
    public ResetPasswordPage(BrowserFixture browser) : base(browser)
    {
    }

    public void Open() => OpenAnonymous("/Security/ResetPassword");

    public bool HasEmailField =>
        Wait.Until(d => d.FindElements(By.CssSelector("input[type='email']")).Any(element => element.Displayed));

    public void SubmitEmail(string email)
    {
        TypeInto(By.CssSelector("input[type='email']"), email);
        ClickButton("Submit");
    }
}
