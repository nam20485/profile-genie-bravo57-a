namespace ProfileGenie.PlaywrightService;

/// <summary>
/// Entry point for the Profile Genie Playwright Automation Service.
/// </summary>
public class Program
{
    /// <summary>
    /// Main entry point for the application.
    /// </summary>
    /// <param name="args">Command line arguments.</param>
    public static void Main(string[] args)
    {
        var builder = Host.CreateApplicationBuilder(args);

        builder.Services.AddHostedService<AutomationWorker>();

        // Add HTTP client for API communication
        builder.Services.AddHttpClient("ApiClient", client =>
        {
            client.Timeout = TimeSpan.FromMinutes(5);
        });

        var host = builder.Build();
        host.Run();
    }
}
