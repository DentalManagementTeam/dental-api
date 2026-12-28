using DMS.Application.Common.Interfaces;
using Microsoft.Extensions.Logging;

namespace DMS.Infrastructure.Services;

public class ErrorLogService : IErrorLogService
{
    private readonly ILogger<ErrorLogService> _logger;

    public ErrorLogService(ILogger<ErrorLogService> logger)
    {
        _logger = logger;
    }

    public Task<int> LogAsync(Exception exception, ErrorLogContext context, CancellationToken cancellationToken = default)
    {
        _logger.LogError(
            exception,
            "Error {StatusCode} {Method} {Path} correlation {CorrelationId}: {ErrorMessage}",
            context.StatusCode,
            context.RequestMethod,
            context.RequestPath,
            context.CorrelationId,
            exception.Message);
        return Task.FromResult(1);
    }
}
