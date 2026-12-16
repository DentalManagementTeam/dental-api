using DMS.Application.Features.Dental;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace DMS.Infrastructure.Notifications;

public class NotificationBackgroundDispatcher : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<NotificationBackgroundDispatcher> _logger;

    public NotificationBackgroundDispatcher(IServiceProvider serviceProvider, ILogger<NotificationBackgroundDispatcher> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("NotificationBackgroundDispatcher service started.");

        // Initial delay before first background run
        await Task.Delay(3000, stoppingToken);

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                using var scope = _serviceProvider.CreateScope();
                var clinicService = scope.ServiceProvider.GetRequiredService<IDentalClinicService>();
                var processed = await clinicService.ProcessPendingDeliveriesBackgroundAsync(stoppingToken);

                if (processed > 0)
                {
                    _logger.LogInformation("NotificationBackgroundDispatcher processed {Count} pending/retry notification deliveries.", processed);
                }
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Error occurred in NotificationBackgroundDispatcher worker iteration.");
            }

            try
            {
                await Task.Delay(5000, stoppingToken);
            }
            catch (OperationCanceledException)
            {
                break;
            }
        }

        _logger.LogInformation("NotificationBackgroundDispatcher service stopping.");
    }
}
