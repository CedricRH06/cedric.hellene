using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace ProjectSetup.Shared.Modules.Common.Data.Seeding
{
    /// <summary>Runs every registered <see cref="IDataSeeder"/> in order. Call after the migrations have been applied.</summary>
    public static class DatabaseSeeder
    {
        public static void SeedDatabases(this IApplicationBuilder app, IConfiguration configuration)
        {
            if (!configuration.GetValue("Database:SeedOnStartup", false)) return;
            using var scope = app.ApplicationServices.CreateScope();
            var log = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("DatabaseSeeder");
            foreach (var seeder in scope.ServiceProvider.GetServices<IDataSeeder>().OrderBy(s => s.Order))
            {
                log.LogInformation("Seeding {Seeder}", seeder.GetType().Name);
                seeder.SeedAsync().GetAwaiter().GetResult();
            }
        }
    }
}
