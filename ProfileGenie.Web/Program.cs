using ProfileGenie.Web.Components;

namespace ProfileGenie.Web;

/// <summary>
/// Entry point for the Profile Genie Web application.
/// </summary>
public class Program
{
    /// <summary>
    /// Main entry point for the application.
    /// </summary>
    /// <param name="args">Command line arguments.</param>
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        builder.Services.AddRazorComponents()
            .AddInteractiveServerComponents();

        // Add HTTP client for API communication
        builder.Services.AddHttpClient("ApiClient", client =>
        {
            // Base address will be configured via Aspire service discovery
            client.Timeout = TimeSpan.FromSeconds(30);
        });

        // Add output caching
        builder.Services.AddOutputCache();

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Error", createScopeForErrors: true);
            app.UseHsts();
        }

        app.UseHttpsRedirection();
        app.UseOutputCache();
        app.UseAntiforgery();
        app.MapStaticAssets();
        app.MapRazorComponents<App>()
            .AddInteractiveServerRenderMode();

        app.Run();
    }
}
