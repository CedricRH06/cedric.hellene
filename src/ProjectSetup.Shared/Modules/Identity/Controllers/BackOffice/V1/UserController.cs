using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ProjectSetup.Shared.Modules.Common.Controllers;
using ProjectSetup.Shared.Modules.Common.Domain.ViewModels;
using ProjectSetup.Shared.Modules.Identity.Domain.Inputs;
using ProjectSetup.Shared.Modules.Identity.Services.User;

namespace ProjectSetup.Shared.Modules.Identity.Controllers.BackOffice.V1;

/// <summary>User administration. No authentication yet: add an authentication filter here when SSO is wired.</summary>
[ApiController]
[ApiVersion("1.0")]
[Route("api/backoffice/identity/user/v{version:apiVersion}")]
public class UserController(ILogger<BaseController> logger, IUserService users) : BaseControllerV1(logger)
{
    [HttpGet("search")]
    public async Task<IActionResult> Search([FromQuery] string? q, [FromQuery] int page = 1, [FromQuery] int pageSize = 50, CancellationToken ct = default)
        => Ok(ApiResponse.Ok(await users.SearchAsync(q, page, pageSize, ct)));

    [HttpGet("get")]
    public async Task<IActionResult> Get([FromQuery] Guid id, CancellationToken ct)
    {
        var u = await users.GetAsync(id, ct);
        return u is null ? NotFound(ApiResponse.Fail($"User {id} not found.", traceId: TraceId)) : Ok(ApiResponse.Ok(u));
    }

    [HttpPost("create")]
    public async Task<IActionResult> Create([FromBody] UserCreateInput input, CancellationToken ct)
        => Ok(ApiResponse.Ok(await users.CreateAsync(input, ct), "User created."));

    [HttpPut("update")]
    public async Task<IActionResult> Update([FromQuery] Guid id, [FromBody] UserUpdateInput input, CancellationToken ct)
        => Ok(ApiResponse.Ok(await users.UpdateAsync(id, input, ct), "User updated."));

    [HttpDelete("delete")]
    public async Task<IActionResult> Delete([FromQuery] Guid id, CancellationToken ct)
    {
        await users.DeleteAsync(id, ct);
        return Ok(ApiResponse.Ok(null, "User deleted."));
    }
}
