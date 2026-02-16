using Microsoft.Playwright;

namespace ProfileGenie.PlaywrightService.Services;

/// <summary>
/// Implementation of browser automation using Playwright.
/// </summary>
public class PlaywrightBrowserService : IBrowserAutomationService, IAsyncDisposable
{
    private readonly ILogger<PlaywrightBrowserService> _logger;
    private IPlaywright? _playwright;
    private IBrowser? _browser;
    private IPage? _page;

    /// <summary>
    /// Initializes a new instance of the <see cref="PlaywrightBrowserService"/> class.
    /// </summary>
    public PlaywrightBrowserService(ILogger<PlaywrightBrowserService> logger)
    {
        _logger = logger;
    }

    /// <inheritdoc />
    public async Task InitializeAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Initializing Playwright browser");

        _playwright = await Playwright.CreateAsync();
        _browser = await _playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Headless = true
        });
        _page = await _browser.NewPageAsync();

        _logger.LogInformation("Playwright browser initialized successfully");
    }

    /// <inheritdoc />
    public async Task NavigateToAsync(string url, CancellationToken cancellationToken = default)
    {
        if (_page == null) throw new InvalidOperationException("Browser not initialized");

        _logger.LogInformation("Navigating to: {Url}", url);
        await _page.GotoAsync(url, new PageGotoOptions { WaitUntil = WaitUntilState.NetworkIdle });
    }

    /// <inheritdoc />
    public async Task FillFieldAsync(string selector, string value, CancellationToken cancellationToken = default)
    {
        if (_page == null) throw new InvalidOperationException("Browser not initialized");

        _logger.LogDebug("Filling field {Selector} with value", selector);
        await _page.FillAsync(selector, value);
    }

    /// <inheritdoc />
    public async Task ClickAsync(string selector, CancellationToken cancellationToken = default)
    {
        if (_page == null) throw new InvalidOperationException("Browser not initialized");

        _logger.LogDebug("Clicking element: {Selector}", selector);
        await _page.ClickAsync(selector);
    }

    /// <inheritdoc />
    public async Task<string> TakeScreenshotAsync(string fileName, CancellationToken cancellationToken = default)
    {
        if (_page == null) throw new InvalidOperationException("Browser not initialized");

        var screenshotPath = Path.Combine("screenshots", fileName);
        Directory.CreateDirectory("screenshots");

        _logger.LogInformation("Taking screenshot: {FileName}", fileName);
        await _page.ScreenshotAsync(new PageScreenshotOptions
        {
            Path = screenshotPath,
            FullPage = true
        });

        return screenshotPath;
    }

    /// <inheritdoc />
    public async ValueTask DisposeAsync()
    {
        _logger.LogInformation("Disposing Playwright browser");

        if (_page != null)
        {
            await _page.CloseAsync();
            _page = null;
        }

        if (_browser != null)
        {
            await _browser.CloseAsync();
            _browser = null;
        }

        _playwright?.Dispose();
        _playwright = null;
    }
}
