using LL.FrontEndTesting.Infrastructure;
using LL.FrontEndTesting.Pages;

namespace LL.FrontEndTesting.Tests;

[Collection(FrontendCollection.Name)]
public class RegisterUserPageTests : IClassFixture<BrowserFixture>
{
    private readonly RegisterUserPage _page;

    public RegisterUserPageTests(BrowserFixture browser)
    {
        _page = new RegisterUserPage(browser);
    }

    [Fact]
    public void ShowsCreateAccountForm()
    {
        _page.Open();

        Assert.Equal("Create New User", _page.Heading("h2"));
    }

    [Fact]
    public void RejectsMismatchedEmails()
    {
        _page.Open();
        _page.ConfirmEmails("one@example.com", "two@example.com");

        Assert.Equal("Emails don't match", _page.FeedbackTitle);
    }
}
