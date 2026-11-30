using Microsoft.Extensions.Logging;

namespace ProjectSetup.Shared.Modules.Common.Controllers
{
    public class BaseControllerV1 : BaseController
    {
        /// <summary>The signed-in user, set in HttpContext.Items["AuthenticatedUser"] by an authentication filter (none wired yet).</summary>
        public object? ModelInToken =>
            HttpContext.Items.TryGetValue("AuthenticatedUser", out var user) ? user : null;

        public BaseControllerV1(ILogger<BaseController> logger) : base(logger)
        {
        }
    }
}
