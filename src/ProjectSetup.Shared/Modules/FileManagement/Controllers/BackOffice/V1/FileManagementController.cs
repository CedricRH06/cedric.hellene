
using Asp.Versioning;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ProjectSetup.Shared.Modules.Common.Controllers;
using ProjectSetup.Shared.Modules.Common.Domain.ViewModels;
using ProjectSetup.Shared.Modules.FileManagement.Services;

namespace ProjectSetup.Shared.Modules.FileManagement.Controllers.BackOffice.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/backoffice/filemanagement/file/v{version:apiVersion}")]
public class FileManagementController(
    ILogger<BaseController> logger,
    IFileManagementService files) : BaseControllerV1(logger)
{
    // Upload a new physical file.
    [HttpPost("upload")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Upload(
        IFormFile file,
        CancellationToken ct)
        => Ok(ApiResponse.Ok(
            await files.UploadAsync(file, cancellationToken: ct),
            "File uploaded."));

    // Attach an existing file to an application record.
    [HttpPost("attach")]
    public async Task<IActionResult> Attach(
        [FromQuery] Guid fileId,
        [FromQuery] string entityType,
        [FromQuery] Guid entityId,
        CancellationToken ct)
        => Ok(ApiResponse.Ok(
            await files.AttachAsync(fileId, entityType, entityId, ct),
            "File attached."));

    // Retrieve file metadata.
    [HttpGet("get")]
    public async Task<IActionResult> Get(
        [FromQuery] Guid id,
        CancellationToken ct)
    {
        var file = await files.GetAsync(id, ct);

        return file is null
            ? NotFound(ApiResponse.Fail(
                $"File {id} not found.",
                traceId: TraceId))
            : Ok(ApiResponse.Ok(file));
    }

    // Retrieve all files attached to a particular record.
    [HttpGet("by-entity")]
    public async Task<IActionResult> GetByEntity(
        [FromQuery] string entityType,
        [FromQuery] Guid entityId,
        CancellationToken ct)
        => Ok(ApiResponse.Ok(
            await files.GetByEntityAsync(entityType, entityId, ct)));

    // Download the physical file.
    [HttpGet("content")]
    public async Task<IActionResult> Download(
        [FromQuery] Guid id,
        CancellationToken ct)
    {
        var result = await files.OpenReadAsync(id, ct);

        if (result is null)
            return NotFound(ApiResponse.Fail(
                $"File {id} not found.",
                traceId: TraceId));

        Response.Headers["X-Content-Type-Options"] = "nosniff";

        return File(
            result.Value.FileStream,
            "application/octet-stream",
            result.Value.Metadata.OriginalFileName);
    }

    // Remove a file association without deleting the physical file. #soft delete
    [HttpDelete("remove-association")]
    public async Task<IActionResult> RemoveAssociation(
        [FromQuery] Guid associationId,
        CancellationToken ct)
    {
        await files.RemoveAssociationAsync(associationId, ct);

        return Ok(ApiResponse.Ok(
            null,
            "File association removed."));
    }

    // Delete a file that is no longer attached to any record.
    [HttpDelete("delete")]
    public async Task<IActionResult> Delete(
        [FromQuery] Guid id,
        CancellationToken ct)
    {
        await files.DeleteAsync(id, ct);

        return Ok(ApiResponse.Ok(
            null,
            "File deleted."));
    }
}
