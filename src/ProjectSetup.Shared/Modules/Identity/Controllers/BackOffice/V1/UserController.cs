
using Asp.Versioning;
using Microsoft.AspNetCore.Http;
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
    public async Task<IActionResult> Search(
        [FromQuery] string? q,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken ct = default)
        => Ok(ApiResponse.Ok(
            await users.SearchWithRolesAsync(q, page, pageSize, ct)));

    [HttpGet("by-roles")]
    public async Task<IActionResult> SearchByRoles(
        [FromQuery] Guid[] roleIds,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken ct = default)
    {
        if (roleIds is null || roleIds.Length == 0)
            return BadRequest(ApiResponse.Fail(
                "At least one role ID must be provided.",
                traceId: TraceId));

        return Ok(ApiResponse.Ok(
            await users.SearchByRoleIdsAsync(roleIds, page, pageSize, ct)));
    }

    [HttpGet("get")]
    public async Task<IActionResult> Get(
        [FromQuery] Guid id,
        CancellationToken ct)
    {
        var u = await users.GetWithRolesAsync(id, ct);

        return u is null
            ? NotFound(ApiResponse.Fail(
                $"User {id} not found.",
                traceId: TraceId))
            : Ok(ApiResponse.Ok(u));
    }

    [HttpGet("roles")]
    public async Task<IActionResult> Roles(
        [FromQuery] Guid id,
        CancellationToken ct)
        => Ok(ApiResponse.Ok(await users.GetRolesAsync(id, ct)));

    [HttpPost("create")]
    public async Task<IActionResult> Create(
        [FromBody] UserCreateInput input,
        CancellationToken ct)
        => Ok(ApiResponse.Ok(
            await users.CreateAsync(input, ct),
            "User created."));

    [HttpPut("update")]
    public async Task<IActionResult> Update(
        [FromQuery] Guid id,
        [FromBody] UserUpdateInput input,
        CancellationToken ct)
        => Ok(ApiResponse.Ok(
            await users.UpdateAsync(id, input, ct),
            "User updated."));

    [HttpDelete("delete")]
    public async Task<IActionResult> Delete(
        [FromQuery] Guid id,
        CancellationToken ct)
    {
        await users.DeleteAsync(id, ct);
        return Ok(ApiResponse.Ok(null, "User deleted."));
    }

    [HttpPost("profile-picture")]
    public async Task<IActionResult> UploadProfilePicture(
        [FromQuery] Guid id,
        IFormFile file,
        CancellationToken ct)
        => Ok(ApiResponse.Ok(
            await users.UploadProfilePictureAsync(id, file, ct),
            "Profile picture uploaded."));

    [HttpGet("profile-picture")]
    public async Task<IActionResult> GetProfilePicture(
        [FromQuery] Guid id,
        CancellationToken ct)
    {
        var file = await users.GetProfilePictureAsync(id, ct);

        return file is null
            ? NotFound(ApiResponse.Fail(
                $"Profile picture for user {id} not found.",
                traceId: TraceId))
            : PhysicalFile(file.Value.FilePath, file.Value.ContentType);
        
    }
}
