using Microsoft.EntityFrameworkCore;
using ProjectSetup.Shared.Modules.Common.Data.Factory.Interfaces;
using ProjectSetup.Shared.Modules.Common.Data.Migrations;
using ProjectSetup.Shared.Modules.Common.Data.Seeding;
using ProjectSetup.Shared.Modules.Identity.Data.Seeding;
using ProjectSetup.Shared.Modules.Common.Startups.Base;
using ProjectSetup.Shared.Modules.Identity.Data.DatabaseContext;
using ProjectSetup.Shared.Modules.Identity.Data.Factory;
using ProjectSetup.Shared.Modules.Identity.Services.User;
using ProjectSetup.Shared.Modules.Identity.Services.Role;

namespace ProjectSetup.AppApi.Startups
{
    // One startup per module (IdentityAppStartUp, <Module>AppStartUp...). Kept in one file; split them when a module grows.

    public class IdentityAppStartUp(IConfiguration configuration) : IAppStartup
    {
        public void ConfigureAppServices(IServiceCollection services)
        {
            services.AddDbContext<IdentityAppDbContext>(o => o.UseNpgsqlWithModuleHistory(configuration.GetConnectionString("App"), "Identity"), ServiceLifetime.Scoped);
            services.AddScoped(typeof(IGuidRepoFactory<>), typeof(IdentityAppGuidRepoFactory<>));
            services.AddScoped<IProfilePictureStorage, ProfilePictureStorage>();
            services.AddScoped<IUserService, UserService>();
            services.AddScoped<IRoleService, RoleService>();
            services.AddScoped<IDataSeeder, IdentitySeeder>();
        }
        public void ConfigureApp(IApplicationBuilder app) { }
    }
}
