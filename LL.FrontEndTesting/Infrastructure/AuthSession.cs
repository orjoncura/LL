using OpenQA.Selenium;

namespace LL.FrontEndTesting.Infrastructure;

public static class AuthSession
{
    public const string TokenKey = "JWT";
    public const string SelectedCourseKey = "SelectedCourse";

    public static void Clear(IWebDriver driver, string baseUrl)
    {
        driver.Navigate().GoToUrl(baseUrl + "/");
        ((IJavaScriptExecutor)driver).ExecuteScript("localStorage.clear();");
    }

    public static void SignIn(IWebDriver driver, string baseUrl)
    {
        Clear(driver, baseUrl);
        ((IJavaScriptExecutor)driver).ExecuteScript(
            "localStorage.setItem(arguments[0], arguments[1]);",
            TokenKey,
            "frontend-test");
    }

    public static void SetSelectedCourse(IWebDriver driver, string text)
    {
        ((IJavaScriptExecutor)driver).ExecuteScript(
            "localStorage.setItem(arguments[0], arguments[1]);",
            SelectedCourseKey,
            text);
    }
}
