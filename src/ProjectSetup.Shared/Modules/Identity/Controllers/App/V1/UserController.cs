using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ProjectSetup.Shared.Modules.Common.Controllers;
using ProjectSetup.Shared.Modules.Common.Domain.ViewModels;
using ProjectSetup.Shared.Modules.Identity.Services.User;

namespace ProjectSetup.Shared.Modules.Identity.Controllers.App.V1;

/// <summary>App-facing user endpoints. Once authentication is wired, replace this with a "me" endpoint
/// that reads the signed-in user from <see cref="BaseControllerV1.ModelInToken"/>.</summary>
[ApiController]
[ApiVersion("1.0")]
[Route("api/app/identity/user/v{version:apiVersion}")]
public class UserController(ILogger<BaseController> logger, IUserService users) : BaseControllerV1(logger)
{
    [HttpGet("get")]
    public async Task<IActionResult> Get([FromQuery] Guid id, CancellationToken ct)
    {
        var u = await users.GetAsync(id, ct);
        return u is null ? NotFound(ApiResponse.Fail($"User {id} not found.", traceId: TraceId)) : Ok(ApiResponse.Ok(u));
    }
}
