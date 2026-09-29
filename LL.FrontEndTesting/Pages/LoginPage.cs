using OpenQA.Selenium;
using LL.FrontEndTesting.Infrastructure;

namespace LL.FrontEndTesting.Pages;

public sealed class LoginPage : PageBase
{
    public LoginPage(BrowserFixture browser) : base(browser)
    {
    }

    public void Open() => OpenAnonymous("/");

    public bool HasEmailField =>
        Wait.Until(d => d.FindElements(By.Id("email")).Any(element => element.Displayed));

    public bool HasPasswordField =>
        Wait.Until(d => d.FindElements(By.Id("password")).Any(element => element.Displayed));

    public void SignIn(string email, string password)
    {
        TypeInto(By.Id("email"), email);
        TypeInto(By.Id("password"), password);
        ((IJavaScriptExecutor)Driver).ExecuteScript(
            "document.querySelector('form.login-form')?.setAttribute('novalidate', 'novalidate');");
        ClickButton("Sign In");
    }
}
