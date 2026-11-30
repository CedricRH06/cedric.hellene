using System.Data.Common;
using System.Diagnostics;
using System.Net;
using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ProjectSetup.Shared.Modules.Common.Domain.ViewModels;
using ProjectSetup.Shared.Modules.Common.Exceptions;

namespace ProjectSetup.Shared.Modules.Common.Infrastructure.Middleware;

/// <summary>Turns exceptions into the ApiResponse envelope and marks the current trace span as failed.</summary>
public class ObservabilityExceptionMiddleware(RequestDelegate next, ILogger<ObservabilityExceptionMiddleware> logger)
{
    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (OperationCanceledException)
        {
            await WriteErrorResponseAsync(context, (int)HttpStatusCode.BadRequest, "Request was cancelled.", null);
        }
        catch (CustomException ex)
        {
            await HandleKnownExceptionAsync(context, ex, ex.StatusCode, ex.Message);
        }
        catch (Exception ex) when (ex is KeyNotFoundException or NotFoundException)
        {
            await HandleKnownExceptionAsync(context, ex, HttpStatusCode.NotFound, ex.Message);
        }
        catch (DuplicateEntryException ex)
        {
            await HandleKnownExceptionAsync(context, ex, HttpStatusCode.Conflict, "A record with the same unique value already exists.");
        }
        catch (Exception ex) when (ex is DbException || ex.InnerException is DbException)
        {
            // Database unreachable / failing: EF wraps it in InvalidOperationException, which must not become a 400.
            await HandleUnhandledExceptionAsync(context, ex);
        }
        catch (Exception ex) when (ex is ArgumentException or InvalidOperationException)
        {
            await HandleKnownExceptionAsync(context, ex, HttpStatusCode.BadRequest, ex.Message);
        }
        catch (UnauthorizedAccessException ex)
        {
            await HandleKnownExceptionAsync(context, ex, HttpStatusCode.Unauthorized, ex.Message);
        }
        catch (Exception ex)
        {
            await HandleUnhandledExceptionAsync(context, ex);
        }
    }

    private async Task HandleKnownExceptionAsync(HttpContext context, Exception ex, HttpStatusCode statusCode, string message)
    {
        MarkCurrentSpanAsError(ex);
        logger.LogWarning(ex, "Request failed: {Message}. Path: {Path}", message, context.Request.Path);
        await WriteErrorResponseAsync(context, (int)statusCode, message, null);
    }

    private async Task HandleUnhandledExceptionAsync(HttpContext context, Exception ex)
    {
        MarkCurrentSpanAsError(ex);
        logger.LogError(ex, "Unhandled exception. Path: {Path}, Method: {Method}", context.Request.Path, context.Request.Method);
        var isDevelopment = context.RequestServices.GetService<IWebHostEnvironment>()?.IsDevelopment() == true;
        var message = isDevelopment ? ex.Message : "An unexpected error occurred.";
        await WriteErrorResponseAsync(context, (int)HttpStatusCode.InternalServerError, message, isDevelopment ? ex.ToString() : null);
    }

    private static void MarkCurrentSpanAsError(Exception ex)
    {
        var activity = Activity.Current;
        if (activity is null) return;
        activity.SetStatus(ActivityStatusCode.Error, ex.Message);
        activity.SetTag("error", true);
        activity.SetTag("exception.type", ex.GetType().FullName);
        activity.SetTag("exception.message", ex.Message);
    }

    private static async Task WriteErrorResponseAsync(HttpContext context, int statusCode, string message, string? additionalDetail)
    {
        if (context.Response.HasStarted) return;
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";
        var traceId = Activity.Current?.Id ?? context.TraceIdentifier;
        var title = statusCode switch
        {
            400 => "Bad Request",
            401 => "Unauthorized",
            403 => "Forbidden",
            404 => "Not Found",
            409 => "Conflict",
            500 => "Internal Server Error",
            _ => "Error"
        };
        var problem = ApiProblemDetails.From(title, statusCode, message,
            instance: context.Request.Path.Value,
            traceId: traceId,
            additionalDetail: additionalDetail);
        var response = ApiResponse.Fail(message, problem, traceId);
        await context.Response.WriteAsync(JsonSerializer.Serialize(response, ApiResponseJsonOptions.Options));
    }
}

public static class ApiResponseJsonOptions
{
    public static JsonSerializerOptions Options { get; } = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
    };
}

public static class ObservabilityExceptionMiddlewareExtensions
{
    public static IApplicationBuilder UseObservabilityExceptionHandling(this IApplicationBuilder app)
        => app.UseMiddleware<ObservabilityExceptionMiddleware>();
}
