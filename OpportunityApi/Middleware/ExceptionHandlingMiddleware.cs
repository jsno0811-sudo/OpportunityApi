using System.Net;
using System.Text.Json;

namespace OpportunityApi.Middleware;

public class ExceptionHandlingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (ArgumentException ex)
        {
            _logger.LogWarning(ex, "Bad request encountered.");
            await WriteResponseAsync(context, (int)HttpStatusCode.BadRequest, "Bad request.", ex.Message);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "Resource not found.");
            await WriteResponseAsync(context, (int)HttpStatusCode.NotFound, "Resource not found.", ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled exception occurred.");
            await WriteResponseAsync(context, (int)HttpStatusCode.InternalServerError, "An unexpected error occurred.", ex.Message);
        }
    }

    private static async Task WriteResponseAsync(HttpContext context, int statusCode, string error, string details)
    {
        context.Response.StatusCode = statusCode;
        context.Response.ContentType = "application/json";

        var response = new
        {
            error,
            details
        };

        var payload = JsonSerializer.Serialize(response);
        await context.Response.WriteAsync(payload);
    }
}
