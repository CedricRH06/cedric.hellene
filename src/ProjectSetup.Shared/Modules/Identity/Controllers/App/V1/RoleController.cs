
using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ProjectSetup.Shared.Modules.Common.Controllers;
using ProjectSetup.Shared.Modules.Common.Domain.ViewModels;
using ProjectSetup.Shared.Modules.Identity.Services.Role;

namespace ProjectSetup.Shared.Modules.Identity.Controllers.App.V1;

/// <summary>App-facing role endpoints.</summary>
[ApiController]
[ApiVersion("1.0")]
[Route("api/app/identity/role/v{version:apiVersion}")]
public class RoleController(
    ILogger<BaseController> logger,
    IRoleService roles) : BaseControllerV1(logger)
{
    [HttpGet("get")]
    public async Task<IActionResult> Get(
        [FromQuery] Guid id,
        CancellationToken ct)
    {
        var role = await roles.GetAsync(id, ct);

        return role is null
            ? NotFound(ApiResponse.Fail(
                $"Role {id} not found.",
                traceId: TraceId))
            : Ok(ApiResponse.Ok(role));
    }

    [HttpGet("search")]
    public async Task<IActionResult> Search(
        [FromQuery] string? q,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken ct = default)
        => Ok(ApiResponse.Ok(
            await roles.SearchByNameAsync(q, page, pageSize, ct)));
}
