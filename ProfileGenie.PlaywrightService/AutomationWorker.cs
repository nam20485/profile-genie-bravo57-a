namespace ProfileGenie.PlaywrightService;

/// <summary>
/// Background service that processes automation jobs using Playwright.
/// </summary>
public class AutomationWorker : BackgroundService
{
    private readonly ILogger<AutomationWorker> _logger;
    private readonly IServiceProvider _serviceProvider;

    /// <summary>
    /// Initializes a new instance of the <see cref="AutomationWorker"/> class.
    /// </summary>
    public AutomationWorker(ILogger<AutomationWorker> logger, IServiceProvider serviceProvider)
    {
        _logger = logger;
        _serviceProvider = serviceProvider;
    }

    /// <summary>
    /// Executes the background service.
    /// </summary>
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("Automation Worker started at: {time}", DateTimeOffset.Now);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                // TODO: Poll for pending automation jobs from the API
                _logger.LogDebug("Checking for pending automation jobs...");

                // TODO: Process any pending jobs using Playwright

                await Task.Delay(TimeSpan.FromSeconds(10), stoppingToken);
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation("Automation Worker is stopping...");
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error occurred while processing automation jobs");
                await Task.Delay(TimeSpan.FromSeconds(30), stoppingToken);
            }
        }

        _logger.LogInformation("Automation Worker stopped at: {time}", DateTimeOffset.Now);
    }
}
