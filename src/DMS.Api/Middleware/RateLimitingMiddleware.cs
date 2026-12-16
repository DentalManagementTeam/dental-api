using System.Collections.Concurrent;
using System.Text.Json;
using DMS.Application.Common.Models;

namespace DMS.Api.Middleware;

public class RateLimitingMiddleware
{
    private class ClientCounter
    {
        public int Count { get; set; }
        public DateTime WindowStartUtc { get; set; }
    }

    private readonly RequestDelegate _next;
    private readonly ConcurrentDictionary<string, ClientCounter> _clients = new();

    private const int StandardLimitPerMinute = 600;
    private const int AuthLimitPerMinute = 12;
    private const int ExportLimitPerMinute = 20;

    public RateLimitingMiddleware(RequestDelegate next)
    {
        _next = next;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var ip = context.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        var path = context.Request.Path.Value?.ToLowerInvariant() ?? string.Empty;

        int limit = StandardLimitPerMinute;
        string category = "standard";

        if (path.Contains("/api/v1/auth/login"))
        {
            limit = AuthLimitPerMinute;
            category = "auth";
        }
        else if (path.Contains("/export") || path.Contains("/reports/export"))
        {
            limit = ExportLimitPerMinute;
            category = "export";
        }

        var key = $"{ip}:{category}";
        var now = DateTime.UtcNow;

        var counter = _clients.AddOrUpdate(key,
            _ => new ClientCounter { Count = 1, WindowStartUtc = now },
            (_, existing) =>
            {
                if (now - existing.WindowStartUtc > TimeSpan.FromMinutes(1))
                {
                    existing.Count = 1;
                    existing.WindowStartUtc = now;
                }
                else
                {
                    existing.Count++;
                }
                return existing;
            });

        if (counter.Count > limit)
        {
            context.Response.StatusCode = StatusCodes.Status429TooManyRequests;
            context.Response.ContentType = "application/json";
            context.Response.Headers["Retry-After"] = "60";

            var response = ApiResponse<object?>.Fail(
                $"Rate limit exceeded. Maximum {limit} requests per minute permitted for this resource. Please wait before retrying.",
                errors: null,
                traceId: context.TraceIdentifier);

            await context.Response.WriteAsync(JsonSerializer.Serialize(response));
            return;
        }

        await _next(context);
    }
}
