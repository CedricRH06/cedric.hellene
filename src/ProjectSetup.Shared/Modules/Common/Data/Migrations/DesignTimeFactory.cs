using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace ProjectSetup.Shared.Modules.Common.Data.Migrations
{
    /// <summary>
    /// Base for the per-module design-time factories used by `dotnet ef` (one migrations folder and one history table
    /// per module). Connection string: PROJECTSETUP_DB env var, then ConnectionStrings:App of
    /// ProjectSetup.AppApi/appsettings(.Development).json, then a local default.
    /// </summary>
    public abstract class DesignTimeFactory<TContext> : IDesignTimeDbContextFactory<TContext> where TContext : DbContext
    {
        protected abstract string Module { get; }
        protected abstract TContext Create(DbContextOptions<TContext> options);

        public TContext CreateDbContext(string[] args)
        {
            var cs = Environment.GetEnvironmentVariable("PROJECTSETUP_DB");
            if (string.IsNullOrEmpty(cs))
            {
                var cfg = new ConfigurationBuilder()
                    .AddJsonFile(Path.Combine(Directory.GetCurrentDirectory(), "..", "ProjectSetup.AppApi", "appsettings.json"), optional: true)
                    .AddJsonFile(Path.Combine(Directory.GetCurrentDirectory(), "..", "ProjectSetup.AppApi", "appsettings.Development.json"), optional: true)
                    .Build();
                cs = cfg.GetConnectionString("App") ?? "Host=localhost;Port=5432;Database=projectsetup;Username=projectsetup;Password=projectsetup";
            }
            var builder = new DbContextOptionsBuilder<TContext>();
            builder.UseNpgsqlWithModuleHistory(cs, Module);
            return Create(builder.Options);
        }
    }
}
