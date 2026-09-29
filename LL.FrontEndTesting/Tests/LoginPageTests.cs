using LL.FrontEndTesting.Infrastructure;
using LL.FrontEndTesting.Pages;

namespace LL.FrontEndTesting.Tests;

[Collection(FrontendCollection.Name)]
public class LoginPageTests : IClassFixture<BrowserFixture>
{
    private readonly LoginPage _page;

    public LoginPageTests(BrowserFixture browser)
    {
        _page = new LoginPage(browser);
    }

    [Fact]
    public void ShowsSignInForm()
    {
        _page.Open();

        Assert.Equal("Welcome Back", _page.Heading("h1"));
        Assert.True(_page.HasEmailField);
        Assert.True(_page.HasPasswordField);
        Assert.True(_page.HasButton("Sign In"));
    }

    [Fact]
    public void RejectsInvalidEmail()
    {
        _page.Open();
        _page.SignIn("bad@email.c", "Password1!");

        Assert.Equal("Error", _page.FeedbackTitle);
        Assert.Contains("Invalid email address format.", _page.FeedbackBody);
    }
}
