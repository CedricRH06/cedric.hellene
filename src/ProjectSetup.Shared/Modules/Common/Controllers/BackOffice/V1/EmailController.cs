using Asp.Versioning;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using ProjectSetup.Shared.Modules.Common.Domain.Inputs;
using ProjectSetup.Shared.Modules.Common.Domain.ViewModels;
using ProjectSetup.Shared.Modules.Common.Services.Email;

namespace ProjectSetup.Shared.Modules.Common.Controllers.BackOffice.V1;

[ApiController]
[ApiVersion("1.0")]
[Route("api/backoffice/common/email/v{version:apiVersion}")]
public class EmailController(
    ILogger<BaseController> logger,
    IEmailService emailService) : BaseControllerV1(logger)
{
    [HttpPost("send")]
    public async Task<IActionResult> Send([FromBody] SendEmailInput input, CancellationToken ct)
    {
        await emailService.SendAsync(input, ct);
        return Ok(ApiResponse.Ok(null, "Email sent."));
    }
}

