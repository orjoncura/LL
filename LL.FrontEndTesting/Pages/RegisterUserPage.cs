using OpenQA.Selenium;
using LL.FrontEndTesting.Infrastructure;

namespace LL.FrontEndTesting.Pages;

public sealed class RegisterUserPage : PageBase
{
    public RegisterUserPage(BrowserFixture browser) : base(browser)
    {
    }

    public void Open() => OpenAnonymous("/Security/RegisterUser");

    public void ConfirmEmails(string email, string confirmEmail)
    {
        var inputs = Wait.Until(d =>
        {
            var found = d.FindElements(By.CssSelector("input[type='email']")).Where(element => element.Displayed).ToList();
            return found.Count >= 2 ? found : null;
        });

        inputs[0].SendKeys(email);
        inputs[1].SendKeys(confirmEmail);
        ClickButton("Confirm");
    }
}
