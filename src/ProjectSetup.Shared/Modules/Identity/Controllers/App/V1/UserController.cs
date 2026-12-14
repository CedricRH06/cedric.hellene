using Asp.Versioning;
using Microsoft.AspNetCore.Http;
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

    [HttpPost("profile-picture")]
    public async Task<IActionResult> UploadProfilePicture([FromQuery] Guid id, IFormFile file, CancellationToken ct)
        => Ok(ApiResponse.Ok(await users.UploadProfilePictureAsync(id, file, ct), "Profile picture uploaded."));

    [HttpGet("profile-picture")]
    public async Task<IActionResult> GetProfilePicture([FromQuery] Guid id, CancellationToken ct)
    {
        var file = await users.GetProfilePictureAsync(id, ct);
        return file is null
            ? NotFound(ApiResponse.Fail($"Profile picture for user {id} not found.", traceId: TraceId))
            : PhysicalFile(file.Value.FilePath, file.Value.ContentType);
    }
}
