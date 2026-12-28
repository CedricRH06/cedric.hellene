
using ProjectSetup.Shared.Modules.Common.Data.Migrations;
using ProjectSetup.Shared.Modules.Common.Services.Email;
using ProjectSetup.Shared.Modules.Common.Startups.Base;
using ProjectSetup.Shared.Modules.FileManagement.Data.DatabaseContext;

namespace ProjectSetup.BackOfficeApi.Startups
{
    public class CommonBackOfficeStartUp(IConfiguration configuration) : IBackOfficeStartup
    {
        public void ConfigureBackOfficeServices(IServiceCollection services)
        {
            services.AddMemoryCache();

            services.Configure<SmtpSettings>(
                configuration.GetSection(SmtpSettings.SectionName));

            services.AddScoped<IEmailService, GoogleSmtpEmailService>();
        }

        public void ConfigureBackOffice(IApplicationBuilder app)
        {
            app.MigrateDatabases(
                configuration,
                typeof(ProjectSetup.Shared.Modules.Identity.Data.DatabaseContext.IdentityBackOfficeDbContext),
                typeof(FileManagementAppDbContext)
            );
        }
    }
}
