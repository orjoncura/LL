using OpenQA.Selenium;
using LL.FrontEndTesting.Infrastructure;

namespace LL.FrontEndTesting.Pages;

public sealed class ExercisesPage : PageBase
{
    public ExercisesPage(BrowserFixture browser) : base(browser)
    {
    }

    public void OpenSignedIn() => OpenSignedIn("/Course/Exercises/1");

    public void MoveWord(string word)
    {
        var button = Wait.Until(d => Row(d, 0).FindElements(By.TagName("button"))
            .FirstOrDefault(element => element.Text.Trim() == word));
        button.Click();
    }

    public bool WordIsInRow(string word, int rowIndex) =>
        Wait.Until(d =>
        {
            var row = TryRow(d, rowIndex);
            return row != null && row.FindElements(By.TagName("button")).Any(element => element.Text.Trim() == word);
        });

    public bool WordIsAbsentFromRow(string word, int rowIndex) =>
        Wait.Until(d =>
        {
            var row = TryRow(d, rowIndex);
            return row != null && row.FindElements(By.TagName("button")).All(element => element.Text.Trim() != word);
        });

    private static IWebElement? TryRow(IWebDriver driver, int index)
    {
        var rows = driver.FindElements(By.CssSelector(".exercise-row"));
        return rows.Count > index ? rows[index] : null;
    }

    private static IWebElement Row(IWebDriver driver, int index) =>
        TryRow(driver, index) ?? throw new NoSuchElementException("Exercise row was not found.");
}
