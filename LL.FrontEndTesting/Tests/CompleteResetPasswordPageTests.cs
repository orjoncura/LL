using LL.FrontEndTesting.Infrastructure;
using LL.FrontEndTesting.Pages;

namespace LL.FrontEndTesting.Tests;

[Collection(FrontendCollection.Name)]
public class CompleteResetPasswordPageTests : IClassFixture<BrowserFixture>
{
    private readonly CompleteResetPasswordPage _page;

    public CompleteResetPasswordPageTests(BrowserFixture browser)
    {
        _page = new CompleteResetPasswordPage(browser);
    }

    [Fact]
    public void ShowsResetForm()
    {
        _page.Open();

        Assert.Equal("Reset Password", _page.Heading("h2"));
    }

    [Fact]
    public void RejectsMismatchedPasswords()
    {
        _page.Open();
        _page.ConfirmPasswords("Password1!", "Password2!");

        Assert.Equal("Passwords don't match", _page.FeedbackTitle);
    }
}
