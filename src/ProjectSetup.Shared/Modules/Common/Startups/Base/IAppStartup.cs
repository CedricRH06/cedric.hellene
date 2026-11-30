using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace ProjectSetup.Shared.Modules.Common.Startups.Base
{
    /// <summary>Per-module registration for the App API. Implementations need a (IConfiguration) constructor.</summary>
    public interface IAppStartup
    {
        void ConfigureAppServices(IServiceCollection services);  // Service registration
        void ConfigureApp(IApplicationBuilder app);  // Middleware configuration
    }
}
