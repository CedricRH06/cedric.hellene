using Microsoft.EntityFrameworkCore;
using ProjectSetup.Shared.Modules.Common.Data.Factory.Interfaces;
using ProjectSetup.Shared.Modules.Common.Data.Migrations;
using ProjectSetup.Shared.Modules.Common.Startups.Base;
using ProjectSetup.Shared.Modules.Identity.Data.DatabaseContext;
using ProjectSetup.Shared.Modules.Identity.Data.Factory;
using ProjectSetup.Shared.Modules.Identity.Services.User;
using ProjectSetup.Shared.Modules.Identity.Services.Role;

namespace ProjectSetup.BackOfficeApi.Startups
{
    // BackOffice registrations: same services, BackOffice-typed contexts (own connection string / pool).

    public class IdentityBackOfficeStartUp(IConfiguration configuration) : IBackOfficeStartup
    {
        public void ConfigureBackOfficeServices(IServiceCollection services)
        {
            services.AddDbContext<IdentityBackOfficeDbContext>(o => o.UseNpgsqlWithModuleHistory(configuration.GetConnectionString("BackOffice"), "Identity"), ServiceLifetime.Scoped);
            services.AddScoped<IdentityAppDbContext>(sp => sp.GetRequiredService<IdentityBackOfficeDbContext>());
            services.AddScoped(typeof(IGuidRepoFactory<>), typeof(IdentityBackOfficeGuidRepoFactory<>));
            services.AddScoped<IProfilePictureStorage, ProfilePictureStorage>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IRoleService, RoleService>();
        }
        public void ConfigureBackOffice(IApplicationBuilder app) { }
    }
}
