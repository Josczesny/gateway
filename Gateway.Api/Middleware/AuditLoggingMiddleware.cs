using System.Diagnostics;

namespace Gateway.Api.Middleware;

public sealed class AuditLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<AuditLoggingMiddleware> _logger;

    public AuditLoggingMiddleware(RequestDelegate next, ILogger<AuditLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var stopwatch = Stopwatch.StartNew();
        await _next(context);
        stopwatch.Stop();

        var actor = context.Request.Headers["X-Api-Key"].FirstOrDefault() ?? "anonymous";
        var ip = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";

        _logger.LogInformation(
            "audit timestamp={Timestamp} actor={Actor} method={Method} path={Path} status={StatusCode} ip={Ip} durationMs={Duration}",
            DateTimeOffset.UtcNow,
            actor,
            context.Request.Method,
            context.Request.Path.Value,
            context.Response.StatusCode,
            ip,
            stopwatch.ElapsedMilliseconds);
    }
}
