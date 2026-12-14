using ProjectSetup.Shared.Modules.Common.Data.Migrations;
using ProjectSetup.Shared.Modules.Common.Services.Email;
using ProjectSetup.Shared.Modules.Common.Startups.Base;

namespace ProjectSetup.BackOfficeApi.Startups
{
    /// <summary>Cross-cutting registrations shared by every module (helpers, settings, e-mail, ...).</summary>
    public class CommonBackOfficeStartUp(IConfiguration configuration) : IBackOfficeStartup
    {
        public void ConfigureBackOfficeServices(IServiceCollection services)
        {
            services.AddMemoryCache();
            services.Configure<SmtpSettings>(configuration.GetSection(SmtpSettings.SectionName));
            services.AddScoped<IEmailService, GoogleSmtpEmailService>();
        }

        public void ConfigureBackOffice(IApplicationBuilder app)
        {
            // Development convenience (Database:MigrateOnStartup = true): apply pending migrations, Identity first.
            app.MigrateDatabases(configuration,
                typeof(Shared.Modules.Identity.Data.DatabaseContext.IdentityBackOfficeDbContext));
        }
    }
}
