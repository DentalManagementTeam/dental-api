using System.Net;
using Microsoft.Extensions.Logging;

namespace DMS.Infrastructure.Resilience;

public interface IResilientRetryPolicy
{
    Task<T> ExecuteAsync<T>(
        Func<Task<T>> action,
        string operationName,
        int maxRetries = 3,
        TimeSpan? initialDelay = null,
        Func<Exception, bool>? isTransientOverride = null,
        CancellationToken ct = default);

    Task ExecuteAsync(
        Func<Task> action,
        string operationName,
        int maxRetries = 3,
        TimeSpan? initialDelay = null,
        Func<Exception, bool>? isTransientOverride = null,
        CancellationToken ct = default);
}

public class ResilientRetryPolicy : IResilientRetryPolicy
{
    private readonly ILogger<ResilientRetryPolicy> _logger;

    public ResilientRetryPolicy(ILogger<ResilientRetryPolicy> logger)
    {
        _logger = logger;
    }

    public async Task<T> ExecuteAsync<T>(
        Func<Task<T>> action,
        string operationName,
        int maxRetries = 3,
        TimeSpan? initialDelay = null,
        Func<Exception, bool>? isTransientOverride = null,
        CancellationToken ct = default)
    {
        var delay = initialDelay ?? TimeSpan.FromMilliseconds(400);
        var attempt = 0;

        while (true)
        {
            ct.ThrowIfCancellationRequested();
            attempt++;

            try
            {
                return await action();
            }
            catch (Exception ex)
            {
                bool isTransient = isTransientOverride?.Invoke(ex) ?? IsTransientException(ex);

                if (!isTransient || attempt >= maxRetries)
                {
                    _logger.LogWarning(ex,
                        "Operation '{OperationName}' failed permanently on attempt {Attempt}/{MaxRetries}. Transient: {IsTransient}. Error: {Message}",
                        operationName, attempt, maxRetries, isTransient, ex.Message);
                    throw;
                }

                // Exponential backoff with jitter
                var jitter = TimeSpan.FromMilliseconds(Random.Shared.Next(50, 200));
                var backoffDelay = TimeSpan.FromMilliseconds(delay.TotalMilliseconds * Math.Pow(2, attempt - 1)) + jitter;

                _logger.LogWarning(ex,
                    "Transient failure in operation '{OperationName}' on attempt {Attempt}/{MaxRetries}. Backing off for {DelayMs}ms before retry. Error: {Message}",
                    operationName, attempt, maxRetries, Math.Round(backoffDelay.TotalMilliseconds), ex.Message);

                await Task.Delay(backoffDelay, ct);
            }
        }
    }

    public async Task ExecuteAsync(
        Func<Task> action,
        string operationName,
        int maxRetries = 3,
        TimeSpan? initialDelay = null,
        Func<Exception, bool>? isTransientOverride = null,
        CancellationToken ct = default)
    {
        await ExecuteAsync<object?>(async () =>
        {
            await action();
            return null;
        }, operationName, maxRetries, initialDelay, isTransientOverride, ct);
    }

    private static bool IsTransientException(Exception ex)
    {
        if (ex is TimeoutException or TaskCanceledException)
            return true;

        if (ex is HttpRequestException httpEx)
        {
            if (httpEx.StatusCode.HasValue)
            {
                var code = (int)httpEx.StatusCode.Value;
                // HTTP 408 (Request Timeout), 429 (Too Many Requests), 500, 502, 503, 504
                return code is 408 or 429 or 500 or 502 or 503 or 504;
            }
            return true; // Network/DNS failure
        }

        // Inner exception check
        if (ex.InnerException != null && IsTransientException(ex.InnerException))
            return true;

        var message = ex.Message.ToLowerInvariant();
        return message.Contains("timeout") ||
               message.Contains("connection reset") ||
               message.Contains("forcibly closed") ||
               message.Contains("temporarily unavailable") ||
               message.Contains("deadlock");
    }
}
