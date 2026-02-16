namespace ProfileGenie.AppHost;

/// <summary>
/// Entry point for the Profile Genie Aspire AppHost.
/// Note: This is a simplified version. Full Aspire orchestration requires the Aspire workload.
/// </summary>
public class Program
{
    /// <summary>
    /// Main entry point for the application.
    /// </summary>
    /// <param name="args">Command line arguments.</param>
    public static void Main(string[] args)
    {
        Console.WriteLine("Profile Genie AppHost");
        Console.WriteLine("=====================");
        Console.WriteLine();
        Console.WriteLine("This is a placeholder AppHost for the Profile Genie application.");
        Console.WriteLine();
        Console.WriteLine("To run the full Aspire orchestration, install the Aspire workload:");
        Console.WriteLine("  dotnet workload install aspire");
        Console.WriteLine();
        Console.WriteLine("Services that would be orchestrated:");
        Console.WriteLine("  - PostgreSQL Database");
        Console.WriteLine("  - Redis Cache");
        Console.WriteLine("  - API Service (ProfileGenie.ApiService)");
        Console.WriteLine("  - Web Frontend (ProfileGenie.Web)");
        Console.WriteLine("  - Playwright Service (ProfileGenie.PlaywrightService)");
        Console.WriteLine();
        Console.WriteLine("To run services individually:");
        Console.WriteLine("  dotnet run --project ProfileGenie.ApiService");
        Console.WriteLine("  dotnet run --project ProfileGenie.Web");
        Console.WriteLine("  dotnet run --project ProfileGenie.PlaywrightService");
    }
}
