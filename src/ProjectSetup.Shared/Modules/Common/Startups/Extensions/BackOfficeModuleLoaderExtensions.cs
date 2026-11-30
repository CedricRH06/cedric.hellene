using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using ProjectSetup.Shared.Modules.Common.Startups.Base;

namespace ProjectSetup.Shared.Modules.Common.Startups.Extensions
{
    public static class BackOfficeModuleLoaderExtensions
    {
        public static void ConfigureBackOfficeServices(this IServiceCollection services, IConfiguration configuration)
        {
            foreach (var module in ModuleLoader.Discover<IBackOfficeStartup>(configuration))
                module.ConfigureBackOfficeServices(services);
        }

        public static void ConfigureBackOffice(this IApplicationBuilder app, IConfiguration configuration)
        {
            foreach (var module in ModuleLoader.Discover<IBackOfficeStartup>(configuration))
                module.ConfigureBackOffice(app);
        }
    }
}
