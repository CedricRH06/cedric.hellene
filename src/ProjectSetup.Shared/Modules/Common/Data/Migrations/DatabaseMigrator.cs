using Microsoft.AspNetCore.Builder;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace ProjectSetup.Shared.Modules.Common.Data.Migrations
{
    /// <summary>
    /// Applies every module's pending EF migrations at start-up when "Database:MigrateOnStartup" is true
    /// (development and single-instance deployments). In production, run the generated init.sql /
    /// `dotnet ef database update` from the pipeline and leave this off. Identity goes first.
    /// </summary>
    public static class DatabaseMigrator
    {
        public static void MigrateDatabases(this IApplicationBuilder app, IConfiguration configuration, params Type[] contextTypesInOrder)
        {
            if (!configuration.GetValue("Database:MigrateOnStartup", false)) return;
            using var scope = app.ApplicationServices.CreateScope();
            var log = scope.ServiceProvider.GetRequiredService<ILoggerFactory>().CreateLogger("DatabaseMigrator");
            foreach (var t in contextTypesInOrder)
            {
                var db = (DbContext)scope.ServiceProvider.GetRequiredService(t);
                var pending = db.Database.GetPendingMigrations().ToList();
                if (pending.Count == 0) { log.LogInformation("{Context}: up to date", t.Name); continue; }
                log.LogInformation("{Context}: applying {Count} migration(s): {Names}", t.Name, pending.Count, string.Join(", ", pending));
                db.Database.Migrate();
            }
        }
    }
}
