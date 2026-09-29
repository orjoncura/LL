using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace LL.FrontEndTesting.Infrastructure;

public abstract class PageBase
{
    private static readonly TimeSpan DefaultTimeout = TimeSpan.FromSeconds(15);
    private static readonly TimeSpan StablePath = TimeSpan.FromSeconds(1);

    protected IWebDriver Driver { get; }

    protected string BaseUrl { get; }

    protected WebDriverWait Wait { get; }

    protected PageBase(BrowserFixture browser)
    {
        Driver = browser.Driver;
        BaseUrl = browser.BaseUrl;
        Wait = new WebDriverWait(Driver, DefaultTimeout)
        {
            PollingInterval = TimeSpan.FromMilliseconds(200)
        };
        Wait.IgnoreExceptionTypes(typeof(StaleElementReferenceException));
    }

    public string CurrentPath
    {
        get
        {
            var path = new Uri(Driver.Url).AbsolutePath;
            return path.Length > 1 ? path.TrimEnd('/') : path;
        }
    }

    protected void Go(string path) => Driver.Navigate().GoToUrl(BaseUrl + path);

    protected void OpenAnonymous(string path)
    {
        AuthSession.Clear(Driver, BaseUrl);
        Go(path);
    }

    protected void OpenSignedIn(string path)
    {
        AuthSession.SignIn(Driver, BaseUrl);
        Go(path);
    }

    public void WaitForPath(string path)
    {
        var expected = Normalize(path);
        Wait.Until(_ => CurrentPath == expected);
    }

    public void WaitForStablePath(string path)
    {
        var expected = Normalize(path);
        DateTime? since = null;
        Wait.Until(_ =>
        {
            if (CurrentPath != expected)
            {
                since = null;
                return false;
            }

            since ??= DateTime.UtcNow;
            return DateTime.UtcNow - since.Value >= StablePath;
        });
    }

    public bool HasVisibleText(string text) =>
        Wait.Until(d => d.FindElement(By.TagName("body")).Text.Contains(text));

    public bool HasLink(string text) =>
        Wait.Until(d => d.FindElements(By.LinkText(text)).Any(element => element.Displayed));

    public bool HasPartialLink(string text) =>
        Wait.Until(d => d.FindElements(By.PartialLinkText(text)).Any(element => element.Displayed));

    public bool HasButton(string text) =>
        Wait.Until(d => d.FindElements(By.TagName("button")).Any(element =>
            element.Displayed && element.Text.Trim() == text));

    public string Heading(string tag)
    {
        return Wait.Until(d =>
        {
            var heading = d.FindElements(By.TagName(tag)).FirstOrDefault(element => element.Displayed);
            var text = heading?.Text.Trim();
            return string.IsNullOrEmpty(text) ? null : text;
        })!;
    }

    protected void TypeInto(By locator, string value)
    {
        var input = Wait.Until(d => d.FindElements(locator).FirstOrDefault(element => element.Displayed));
        input.Clear();
        input.SendKeys(value);
    }

    protected void ClickButton(string text)
    {
        var button = Wait.Until(d => d.FindElements(By.TagName("button")).FirstOrDefault(element =>
            element.Displayed && element.Text.Trim() == text));
        button.Click();
    }

    public string FeedbackTitle =>
        Wait.Until(d => d.FindElement(By.CssSelector("h3.feedback-title"))).Text.Trim();

    public string FeedbackBody =>
        Wait.Until(d => d.FindElement(By.CssSelector(".feedback-details"))).Text;

    private static string Normalize(string path)
    {
        if (string.IsNullOrEmpty(path) || path == "/")
            return "/";

        return path.TrimEnd('/');
    }
}
