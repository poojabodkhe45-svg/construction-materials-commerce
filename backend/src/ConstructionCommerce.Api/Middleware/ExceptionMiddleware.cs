using System.Net;
using System.Text.Json;
namespace ConstructionCommerce.Api.Middleware;
public class ExceptionMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionMiddleware> _logger;
    public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger) { _next = next; _logger = logger; }
    public async Task InvokeAsync(HttpContext context)
    {
        try { await _next(context); }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Unhandled API error");
            context.Response.ContentType = "application/json";
            context.Response.StatusCode = ex switch { UnauthorizedAccessException => (int)HttpStatusCode.Unauthorized, InvalidOperationException => (int)HttpStatusCode.BadRequest, _ => (int)HttpStatusCode.InternalServerError };
            await context.Response.WriteAsync(JsonSerializer.Serialize(new { error = ex.Message, traceId = context.TraceIdentifier }));
        }
    }
}
