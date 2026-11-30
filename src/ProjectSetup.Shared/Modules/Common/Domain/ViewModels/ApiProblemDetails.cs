using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace ProjectSetup.Shared.Modules.Common.Domain.ViewModels;

public class ApiProblemDetails
{
    public string? Type { get; set; }
    public string Title { get; set; } = string.Empty;
    public int Status { get; set; }
    public string Detail { get; set; } = string.Empty;
    public string? Instance { get; set; }
    public string? TraceId { get; set; }
    public Dictionary<string, string[]>? Errors { get; set; }
    public string? AdditionalDetail { get; set; }

    public static ApiProblemDetails FromValidation(
        ModelStateDictionary modelState,
        int status = 400,
        string? instance = null,
        string? traceId = null)
    {
        var errors = modelState
            .Where(ms => ms.Value?.Errors.Count > 0)
            .ToDictionary(
                kv => kv.Key,
                kv => kv.Value!.Errors.Select(e => string.IsNullOrEmpty(e.ErrorMessage) ? "Invalid value." : e.ErrorMessage).ToArray());

        return new ApiProblemDetails
        {
            Type = "https://tools.ietf.org/html/rfc7231#section-6.5.1",
            Title = "One or more validation errors occurred.",
            Status = status,
            Detail = "See the 'errors' property for field-level details.",
            Instance = instance,
            TraceId = traceId,
            Errors = errors.Count > 0 ? errors : null
        };
    }

    public static ApiProblemDetails From(
        string title,
        int status,
        string detail,
        string? instance = null,
        string? traceId = null,
        string? type = null,
        string? additionalDetail = null)
    {
        return new ApiProblemDetails
        {
            Type = type,
            Title = title,
            Status = status,
            Detail = detail,
            Instance = instance,
            TraceId = traceId,
            AdditionalDetail = additionalDetail
        };
    }
}
