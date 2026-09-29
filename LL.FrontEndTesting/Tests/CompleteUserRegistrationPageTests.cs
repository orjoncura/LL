using LL.FrontEndTesting.Infrastructure;
using LL.FrontEndTesting.Pages;

namespace LL.FrontEndTesting.Tests;

[Collection(FrontendCollection.Name)]
public class CompleteUserRegistrationPageTests : IClassFixture<BrowserFixture>
{
    private readonly CompleteUserRegistrationPage _page;

    public CompleteUserRegistrationPageTests(BrowserFixture browser)
    {
        _page = new CompleteUserRegistrationPage(browser);
    }

    [Fact]
    public void ShowsRegistrationForm()
    {
        _page.Open();

        Assert.Equal("User Registration", _page.Heading("h2"));
    }

    [Fact]
    public void RejectsWeakPassword()
    {
        _page.Open();
        _page.ConfirmPasswords("password", "password");

        Assert.Equal("Invalid Password", _page.FeedbackTitle);
    }
}
