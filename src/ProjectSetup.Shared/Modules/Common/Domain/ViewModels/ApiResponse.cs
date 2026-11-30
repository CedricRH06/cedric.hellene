using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace ProjectSetup.Shared.Modules.Common.Domain.ViewModels;

/// <summary>Standard envelope for all API responses (success and error).</summary>
public class ApiResponse
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public object? Result { get; set; }
    public object? Error { get; set; }
    public string? TraceId { get; set; }

    public static ApiResponse Ok(object? result = null, string message = "Success")
        => new() { Success = true, Message = message, Result = result };

    public static ApiResponse Fail(string message, object? error = null, string? traceId = null)
        => new() { Success = false, Message = message, Error = error, TraceId = traceId };

    public static ApiResponse FailValidation(
        ModelStateDictionary modelState,
        int status = 400,
        string? instance = null,
        string? traceId = null)
    {
        var problem = ApiProblemDetails.FromValidation(modelState, status, instance, traceId);
        return new ApiResponse
        {
            Success = false,
            Message = "Validation failed.",
            Error = problem,
            TraceId = traceId
        };
    }
}
