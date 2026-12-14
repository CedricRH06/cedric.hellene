using System.ComponentModel.DataAnnotations;

namespace ProjectSetup.Shared.Modules.Common.Domain.Inputs;

public class SendEmailInput
{
    [Required, EmailAddress, MaxLength(254)]
    public string To { get; set; } = string.Empty;

    [Required, MaxLength(250)]
    public string Subject { get; set; } = string.Empty;

    [Required]
    public string Body { get; set; } = string.Empty;

    public bool IsHtml { get; set; } = true;
}

