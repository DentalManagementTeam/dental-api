using System.Diagnostics;
using DMS.Infrastructure.Diagnostics;
using Serilog.Context;

namespace DMS.Api.Middleware;

public class PerformanceLoggingMiddleware
{
    private readonly RequestDelegate _next;
    private readonly ILogger<PerformanceLoggingMiddleware> _logger;

    public PerformanceLoggingMiddleware(RequestDelegate next, ILogger<PerformanceLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context, IPerformanceMonitor monitor)
    {
        var sw = Stopwatch.StartNew();
        var correlationId = context.TraceIdentifier;

        var operatorName = context.Request.Headers["x-operator-name"].FirstOrDefault() ??
                           context.Request.Headers["x-operator"].FirstOrDefault() ?? "Anonymous";
        var userRole = context.Request.Headers["x-user-role"].FirstOrDefault() ?? "Guest";
        var clientIp = context.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1";

        using (LogContext.PushProperty("CorrelationId", correlationId))
        using (LogContext.PushProperty("OperatorName", operatorName))
        using (LogContext.PushProperty("UserRole", userRole))
        using (LogContext.PushProperty("ClientIp", clientIp))
        {
            context.Response.OnStarting(() =>
            {
                if (!context.Response.HasStarted)
                {
                    context.Response.Headers["Server-Timing"] = $"app;dur={sw.ElapsedMilliseconds}";
                }
                return Task.CompletedTask;
            });

            try
            {
                await _next(context);
            }
            finally
            {
                sw.Stop();
                var elapsedMs = sw.ElapsedMilliseconds;
                var statusCode = context.Response.StatusCode;

                monitor.RecordRequest(elapsedMs, statusCode);

                if (elapsedMs > 500)
                {
                    _logger.LogWarning(
                        "PERFORMANCE ALERT: Slow operation detected on {Method} {Path} (Status {StatusCode}) took {ElapsedMs}ms by {Operator} ({Role}) from {Ip}",
                        context.Request.Method,
                        context.Request.Path,
                        statusCode,
                        elapsedMs,
                        operatorName,
                        userRole,
                        clientIp);
                }
            }
        }
    }
}
