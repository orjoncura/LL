using OpenQA.Selenium;
using LL.FrontEndTesting.Infrastructure;

namespace LL.FrontEndTesting.Pages;

public sealed class CompleteUserRegistrationPage : PageBase
{
    public CompleteUserRegistrationPage(BrowserFixture browser) : base(browser)
    {
    }

    public void Open() => OpenAnonymous("/Security/CompleteUserRegistration");

    public void ConfirmPasswords(string password, string confirmPassword)
    {
        FillPasswords(password, confirmPassword);
        ClickButton("Confirm");
    }

    private void FillPasswords(string password, string confirmPassword)
    {
        var inputs = Wait.Until(d =>
        {
            var found = d.FindElements(By.CssSelector("input[type='password']")).Where(element => element.Displayed).ToList();
            return found.Count >= 2 ? found : null;
        });

        inputs[0].SendKeys(password);
        inputs[1].SendKeys(confirmPassword);
    }
}
