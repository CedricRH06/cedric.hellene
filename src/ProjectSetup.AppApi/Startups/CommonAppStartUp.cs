using ProjectSetup.Shared.Modules.Common.Data.Migrations;
using ProjectSetup.Shared.Modules.Common.Data.Seeding;
using ProjectSetup.Shared.Modules.Common.Services.Email;
using ProjectSetup.Shared.Modules.Common.Startups.Base;

namespace ProjectSetup.AppApi.Startups
{
    /// <summary>Cross-cutting registrations shared by every module (helpers, settings, e-mail, ...).</summary>
    public class CommonAppStartUp(IConfiguration configuration) : IAppStartup
    {
        public void ConfigureAppServices(IServiceCollection services)
        {
            services.AddMemoryCache();
            services.Configure<SmtpSettings>(configuration.GetSection(SmtpSettings.SectionName));
            services.AddScoped<IEmailService, GoogleSmtpEmailService>();
        }

        public void ConfigureApp(IApplicationBuilder app)
        {
            // Development convenience (Database:MigrateOnStartup = true): apply pending migrations, Identity first.
            app.MigrateDatabases(configuration,
                typeof(Shared.Modules.Identity.Data.DatabaseContext.IdentityAppDbContext));

            // Development convenience (Database:SeedOnStartup = true): sample data of every module (IDataSeeder).
            app.SeedDatabases(configuration);
        }
    }
}
