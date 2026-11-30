using ProjectSetup.BackOfficeApi.Startups.Base;
using Serilog;

public partial class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add service defaults & Aspire components.
        builder.AddServiceDefaults();

        builder.Services.AddProblemDetails();

        // Configure logging using Serilog
        builder.Host.UseSerilog((hostingContext, loggerConfiguration) =>
        {
            loggerConfiguration.ReadFrom.Configuration(hostingContext.Configuration)
                .Enrich.FromLogContext();
        });

        // Add environment variables as a configuration source
        builder.Configuration.AddEnvironmentVariables();

        // Use the BackOfficeStartUp class to register services and middleware
        var startup = new BackOfficeStartUp(builder);
        startup.ConfigureServices(builder.Services);

        var app = builder.Build();

        startup.Configure(app, builder.Environment);

        await app.RunAsync();
    }
}
