using System.Net;
using System.Text.Json;
using UnitConversion.API.Models;

namespace UnitConversion.API.Middleware;

/// <summary>
/// Catches unhandled exceptions and returns a consistent JSON error envelope.
/// This keeps controller code clean — controllers only handle the happy path.
/// </summary>
public sealed class GlobalExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<GlobalExceptionMiddleware> _logger;

    public GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger)
    {
        _next   = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception on {Method} {Path}",
                context.Request.Method, context.Request.Path);

            await WriteErrorAsync(context, ex);
        }
    }

    private static Task WriteErrorAsync(HttpContext context, Exception ex)
    {
        var (statusCode, errorCode) = ex switch
        {
            ArgumentException          => (HttpStatusCode.BadRequest,           "INVALID_ARGUMENT"),
            NotSupportedException      => (HttpStatusCode.UnprocessableEntity,  "UNSUPPORTED_OPERATION"),
            _                          => (HttpStatusCode.InternalServerError,  "INTERNAL_ERROR")
        };

        var body = new ErrorResponse
        {
            Code    = errorCode,
            Message = statusCode == HttpStatusCode.InternalServerError
                        ? "An unexpected error occurred. Please try again later."
                        : ex.Message
        };

        context.Response.ContentType = "application/json";
        context.Response.StatusCode  = (int)statusCode;

        return context.Response.WriteAsync(
            JsonSerializer.Serialize(body, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            }));
    }
}
