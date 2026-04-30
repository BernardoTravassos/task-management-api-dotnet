using System.Net;
using System.Text.Json;
using FluentValidation;
using TaskManagement.Domain.Exceptions;

namespace TaskManagement.API.Middleware;

public class ExceptionHandlingMiddleware(
    RequestDelegate next,
    ILogger<ExceptionHandlingMiddleware> logger)
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await next(context);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Unhandled exception occurred: {Message}", ex.Message);
            await HandleExceptionAsync(context, ex);
        }
    }

    private static async Task HandleExceptionAsync(HttpContext context, Exception exception)
    {
        var (statusCode, title, detail, errors) = MapException(exception);

        context.Response.ContentType = "application/problem+json";
        context.Response.StatusCode = (int)statusCode;

        var problemDetails = new Dictionary<string, object?>
        {
            ["type"] = GetRfcType(statusCode),
            ["title"] = title,
            ["status"] = (int)statusCode,
            ["detail"] = detail,
            ["traceId"] = context.TraceIdentifier
        };

        if (errors is not null)
            problemDetails["errors"] = errors;

        await context.Response.WriteAsync(JsonSerializer.Serialize(problemDetails, JsonOptions));
    }

    private static (HttpStatusCode StatusCode, string Title, string Detail, object? Errors) MapException(Exception exception) =>
        exception switch
        {
            ValidationException validationEx => (
                HttpStatusCode.BadRequest,
                "Validation Failed",
                "One or more validation errors occurred.",
                validationEx.Errors
                    .GroupBy(e => e.PropertyName)
                    .ToDictionary(
                        g => g.Key,
                        g => g.Select(e => e.ErrorMessage).ToArray())),

            NotFoundException notFoundEx => (
                HttpStatusCode.NotFound,
                "Resource Not Found",
                notFoundEx.Message,
                null),

            DomainException domainEx => (
                HttpStatusCode.BadRequest,
                "Business Rule Violation",
                domainEx.Message,
                null),

            UnauthorizedAccessException unauthorizedEx => (
                HttpStatusCode.Unauthorized,
                "Unauthorized",
                unauthorizedEx.Message,
                null),

            ForbiddenAccessException forbiddenEx => (
                HttpStatusCode.Forbidden,
                "Forbidden",
                forbiddenEx.Message,
                null),

            InvalidOperationException invalidOpEx => (
                HttpStatusCode.Conflict,
                "Conflict",
                invalidOpEx.Message,
                null),

            _ => (
                HttpStatusCode.InternalServerError,
                "Internal Server Error",
                "An unexpected error occurred. Please try again later.",
                null)
        };

    private static string GetRfcType(HttpStatusCode statusCode) => statusCode switch
    {
        HttpStatusCode.BadRequest => "https://tools.ietf.org/html/rfc7231#section-6.5.1",
        HttpStatusCode.Unauthorized => "https://tools.ietf.org/html/rfc7235#section-3.1",
        HttpStatusCode.Forbidden => "https://tools.ietf.org/html/rfc7231#section-6.5.3",
        HttpStatusCode.NotFound => "https://tools.ietf.org/html/rfc7231#section-6.5.4",
        HttpStatusCode.Conflict => "https://tools.ietf.org/html/rfc7231#section-6.5.8",
        _ => "https://tools.ietf.org/html/rfc7231#section-6.6.1"
    };
}
