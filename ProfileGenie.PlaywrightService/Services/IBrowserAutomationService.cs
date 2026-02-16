namespace ProfileGenie.PlaywrightService.Services;

/// <summary>
/// Interface for browser automation services.
/// </summary>
public interface IBrowserAutomationService
{
    /// <summary>
    /// Initializes the browser instance.
    /// </summary>
    Task InitializeAsync(CancellationToken cancellationToken = default);

    /// <summary>
    /// Navigates to the specified URL.
    /// </summary>
    Task NavigateToAsync(string url, CancellationToken cancellationToken = default);

    /// <summary>
    /// Fills a form field with the specified value.
    /// </summary>
    Task FillFieldAsync(string selector, string value, CancellationToken cancellationToken = default);

    /// <summary>
    /// Clicks an element matching the selector.
    /// </summary>
    Task ClickAsync(string selector, CancellationToken cancellationToken = default);

    /// <summary>
    /// Takes a screenshot of the current page.
    /// </summary>
    Task<string> TakeScreenshotAsync(string fileName, CancellationToken cancellationToken = default);

    /// <summary>
    /// Disposes the browser instance.
    /// </summary>
    ValueTask DisposeAsync();
}
