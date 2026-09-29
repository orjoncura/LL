using LL.FrontEndTesting.Infrastructure;
using LL.FrontEndTesting.Pages;

namespace LL.FrontEndTesting.Tests;

[Collection(FrontendCollection.Name)]
public class ResetPasswordPageTests : IClassFixture<BrowserFixture>
{
    private readonly ResetPasswordPage _page;

    public ResetPasswordPageTests(BrowserFixture browser)
    {
        _page = new ResetPasswordPage(browser);
    }

    [Fact]
    public void ShowsResetForm()
    {
        _page.Open();

        Assert.Equal("Fluente", _page.Heading("h2"));
        Assert.True(_page.HasEmailField);
        Assert.True(_page.HasButton("Submit"));
    }

    [Fact]
    public void RejectsInvalidEmail()
    {
        _page.Open();
        _page.SubmitEmail("not-an-email");

        Assert.Equal("Invalid Email", _page.FeedbackTitle);
    }
}
