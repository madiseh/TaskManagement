using System.Net;
using System.Text.Json;
using TaskManagement.Application.Results;

namespace TaskManagement.API.Middleware;

public sealed class GlobalExceptionMiddleware(RequestDelegate next, ILogger<GlobalExceptionMiddleware> logger) {
    public async Task InvokeAsync(HttpContext c) {
        try {
            await next(c);
        }
        catch (Exception ex) {
            logger.LogError(ex, "Unhandled exception for {Method} {Path}", c.Request.Method, c.Request.Path);
            c.Response.StatusCode = (int)HttpStatusCode.InternalServerError;
            c.Response.ContentType = "application/json";
            await c.Response.WriteAsync(JsonSerializer.Serialize(Result.Failure("An unexpected error occurred.")));
        }
    }
}
