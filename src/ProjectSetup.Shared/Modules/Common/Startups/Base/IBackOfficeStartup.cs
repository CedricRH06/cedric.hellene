using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace ProjectSetup.Shared.Modules.Common.Startups.Base
{
    /// <summary>Per-module registration for the BackOffice API. Implementations need a (IConfiguration) constructor.</summary>
    public interface IBackOfficeStartup
    {
        void ConfigureBackOfficeServices(IServiceCollection services);  // Service registration
        void ConfigureBackOffice(IApplicationBuilder app);  // Middleware configuration
    }
}
