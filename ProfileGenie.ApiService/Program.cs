using ProfileGenie.Data.Context;
using ProfileGenie.Data.Repositories;

namespace ProfileGenie.ApiService;

/// <summary>
/// Entry point for the Profile Genie API Service.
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
        builder.Services.AddControllers();
        builder.Services.AddOpenApi();
        builder.Services.AddEndpointsApiExplorer();
        builder.Services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new() { Title = "Profile Genie API", Version = "v1" });
        });

        // Add DbContext
        builder.Services.AddDbContext<ProfileGenieDbContext>(options =>
        {
            // Connection string will be configured via Aspire service discovery
        });

        // Add repositories
        builder.Services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.UseSwagger();
            app.UseSwaggerUI();
            app.MapOpenApi();
        }

        app.UseHttpsRedirection();
        app.UseAuthorization();
        app.MapControllers();

        app.Run();
    }
}
