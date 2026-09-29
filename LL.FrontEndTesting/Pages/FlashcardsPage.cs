using LL.FrontEndTesting.Infrastructure;

namespace LL.FrontEndTesting.Pages;

public sealed class FlashcardsPage : PageBase
{
    public FlashcardsPage(BrowserFixture browser) : base(browser)
    {
    }

    public void OpenSignedInWithoutCourse() => OpenSignedIn("/Course/Flashcards/1");

    public void OpenSignedInWithCourse(string courseText)
    {
        AuthSession.SignIn(Driver, BaseUrl);
        AuthSession.SetSelectedCourse(Driver, courseText);
        Go("/Course/Flashcards/1");
    }
}
