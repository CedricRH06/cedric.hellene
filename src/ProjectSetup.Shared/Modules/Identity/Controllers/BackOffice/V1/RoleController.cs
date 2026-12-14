
using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ProjectSetup.Shared.Modules.Common.Controllers;
using ProjectSetup.Shared.Modules.Common.Domain.ViewModels;
using ProjectSetup.Shared.Modules.Identity.Domain.Inputs;
using ProjectSetup.Shared.Modules.Identity.Services.Role;

namespace ProjectSetup.Shared.Modules.Identity.Controllers.BackOffice.V1;

/// <summary>Role administration. No authentication yet: add an authentication filter when SSO is wired.</summary>
[ApiController]
[ApiVersion("1.0")]
[Route("api/backoffice/identity/role/v{version:apiVersion}")]
public class RoleController(
    ILogger<BaseController> logger,
    IRoleService roles) : BaseControllerV1(logger)
{
    [HttpGet("search")]
    public async Task<IActionResult> Search(
        [FromQuery] string? q,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken ct = default)
        => Ok(ApiResponse.Ok(
            await roles.SearchAsync(q, page, pageSize, ct)));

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

    [HttpPost("create")]
    public async Task<IActionResult> Create(
        [FromBody] RoleCreateInput input,
        CancellationToken ct)
        => Ok(ApiResponse.Ok(
            await roles.CreateAsync(input, ct),
            "Role created."));

    [HttpPut("update")]
    public async Task<IActionResult> Update(
        [FromQuery] Guid id,
        [FromBody] RoleUpdateInput input,
        CancellationToken ct)
        => Ok(ApiResponse.Ok(
            await roles.UpdateAsync(id, input, ct),
            "Role updated."));

    [HttpDelete("delete")]
    public async Task<IActionResult> Delete(
        [FromQuery] Guid id,
        CancellationToken ct)
    {
        await roles.DeleteAsync(id, ct);

        return Ok(ApiResponse.Ok(null, "Role deleted."));
    }

    [HttpPut("restore")]
    public async Task<IActionResult> Restore(
        [FromQuery] Guid id,
        CancellationToken ct)
    {
        await roles.RestoreAsync(id, ct);

        return Ok(ApiResponse.Ok(
            null,
            "Role restored. Previous user-role assignments remain inactive."));
    }

    [HttpGet("users")]
    public async Task<IActionResult> Users(
        [FromQuery] Guid? id,
        [FromQuery] string? name,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken ct = default)
        => Ok(ApiResponse.Ok(
            await roles.GetUsersAsync(id, name, page, pageSize, ct)));

    [HttpPost("assign")]
    public async Task<IActionResult> Assign(
        [FromBody] UserRolesAssignmentInput input,
        CancellationToken ct)
        => Ok(ApiResponse.Ok(
            await roles.AssignAsync(input, ct),
            "Roles assigned."));

    [HttpPost("unassign")]
    public async Task<IActionResult> Unassign(
        [FromBody] UserRolesAssignmentInput input,
        CancellationToken ct)
        => Ok(ApiResponse.Ok(
            await roles.UnassignAsync(input, ct),
            "Roles unassigned."));
}
