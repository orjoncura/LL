using LL.FrontEndTesting.Infrastructure;
using LL.FrontEndTesting.Pages;

namespace LL.FrontEndTesting.Tests;

[Collection(FrontendCollection.Name)]
public class FlashcardsPageTests : IClassFixture<BrowserFixture>
{
    private readonly FlashcardsPage _page;

    public FlashcardsPageTests(BrowserFixture browser)
    {
        _page = new FlashcardsPage(browser);
    }

    [Fact]
    public void StaysOnFlashcardsWhenCourseIsSelected()
    {
        _page.OpenSignedInWithCourse("Selected course text");

        _page.WaitForStablePath("/Course/Flashcards/1");
        Assert.True(_page.HasLink("Fluente"));
    }

    [Fact]
    public void SendsVisitorsToCourseListWithoutSelectedCourse()
    {
        _page.OpenSignedInWithoutCourse();

        _page.WaitForPath("/Course/CourseList");
    }
}
