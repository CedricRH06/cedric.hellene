using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ProjectSetup.Shared.Modules.Common.Startups.Base;

namespace ProjectSetup.Shared.Modules.Common.Startups.Extensions
{
    public static class AppModuleLoaderExtensions
    {
        public static void ConfigureAppServices(this IServiceCollection services, IConfiguration configuration)
        {
            foreach (var module in ModuleLoader.Discover<IAppStartup>(configuration))
                module.ConfigureAppServices(services);
        }

        public static void ConfigureApp(this IApplicationBuilder app, IConfiguration configuration)
        {
            foreach (var module in ModuleLoader.Discover<IAppStartup>(configuration))
                module.ConfigureApp(app);
        }
    }
}
