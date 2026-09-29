using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace LL.FrontEndTesting.Infrastructure;

public sealed class BrowserFixture : IDisposable
{
    public IWebDriver Driver { get; }

    public string BaseUrl { get; }

    public BrowserFixture()
    {
        BaseUrl = (Environment.GetEnvironmentVariable("LL_FRONTEND_URL") ?? "http://localhost:3000").TrimEnd('/');

        var options = new ChromeOptions();
        if (!ShowBrowser())
            options.AddArgument("--headless=new");
        options.AddArgument("--no-sandbox");
        options.AddArgument("--disable-dev-shm-usage");
        options.AddArgument("--window-size=1280,800");

        var binary = ResolveChromeBinary();
        if (binary != null)
            options.BinaryLocation = binary;

        var chrome = new ChromeDriver(options);
        chrome.ExecuteCdpCommand("Page.addScriptToEvaluateOnNewDocument", new Dictionary<string, object?>
        {
            ["source"] = """
                (() => {
                  const originalFetch = window.fetch.bind(window);
                  window.fetch = (input, init) => {
                    const raw = typeof input === 'string' ? input : (input && input.url) || '';
                    let target;
                    try {
                      target = new URL(raw, window.location.href);
                    } catch {
                      return originalFetch(input, init);
                    }

                    if (target.origin === window.location.origin)
                      return originalFetch(input, init);

                    return Promise.reject(new TypeError('Failed to fetch'));
                  };
                })();
                """
        });

        Driver = chrome;
        Driver.Manage().Timeouts().ImplicitWait = TimeSpan.Zero;
        Driver.Manage().Timeouts().PageLoad = TimeSpan.FromSeconds(30);
    }

    public void Dispose()
    {
        Driver.Quit();
        Driver.Dispose();
    }

    private static bool ShowBrowser()
    {
        var value = Environment.GetEnvironmentVariable("LL_SHOW_BROWSER");
        if (string.IsNullOrWhiteSpace(value))
            return false;

        return value.Trim().ToLowerInvariant() is "1" or "true" or "yes" or "on";
    }

    private static string? ResolveChromeBinary()
    {
        var configured = Environment.GetEnvironmentVariable("CHROME_BIN");
        if (!string.IsNullOrWhiteSpace(configured) && File.Exists(configured))
            return configured;

        string[] candidates =
        [
            "/usr/bin/google-chrome",
            "/usr/bin/google-chrome-stable",
            "/usr/bin/chromium",
            "/usr/bin/chromium-browser"
        ];

        return candidates.FirstOrDefault(File.Exists);
    }
}
