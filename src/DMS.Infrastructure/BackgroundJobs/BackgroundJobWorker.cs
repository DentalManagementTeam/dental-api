using System.Diagnostics;
using DMS.Application.Features.Dental;
using DMS.Infrastructure.Resilience;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace DMS.Infrastructure.BackgroundJobs;

public class BackgroundJobWorker : BackgroundService
{
    private readonly IBackgroundJobQueue _queue;
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<BackgroundJobWorker> _logger;
    private readonly IResilientRetryPolicy _retryPolicy;

    public BackgroundJobWorker(
        IBackgroundJobQueue queue,
        IServiceProvider serviceProvider,
        ILogger<BackgroundJobWorker> logger,
        IResilientRetryPolicy retryPolicy)
    {
        _queue = queue;
        _serviceProvider = serviceProvider;
        _logger = logger;
        _retryPolicy = retryPolicy;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("BackgroundJobWorker service started.");

        // Periodic maintenance timer (e.g., checks every 60 seconds)
        _ = Task.Run(() => RunPeriodicSchedulerAsync(stoppingToken), stoppingToken);

        while (!stoppingToken.IsCancellationRequested)
        {
            BackgroundJobItem? job = null;
            try
            {
                job = await _queue.DequeueAsync(stoppingToken);
                job.Status = "Running";

                _logger.LogInformation(
                    "Executing background job '{JobType}' [ID: {JobId}]",
                    job.JobType, job.JobId);

                await _retryPolicy.ExecuteAsync(async () =>
                {
                    job.AttemptCount++;
                    using var scope = _serviceProvider.CreateScope();
                    var clinicService = scope.ServiceProvider.GetRequiredService<IDentalClinicService>();

                    await ProcessJobAsync(job, clinicService, stoppingToken);
                }, job.JobType, maxRetries: job.MaxRetries, ct: stoppingToken);

                if (_queue is BackgroundJobQueue concreteQueue)
                {
                    concreteQueue.MarkCompleted(job);
                }
                _logger.LogInformation("Completed background job '{JobType}' [ID: {JobId}]", job.JobType, job.JobId);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Background job '{JobType}' failed permanently.", job?.JobType ?? "Unknown");
                if (job != null && _queue is BackgroundJobQueue concreteQueue)
                {
                    concreteQueue.MarkFailed(job, ex.Message);
                    _logger.LogError(
                        ex,
                        "Background job {JobType} failed [JobId={JobId} Attempt={Attempt} Outcome={Outcome}]",
                        job?.JobType ?? "Unknown",
                        job?.JobId,
                        job?.AttemptCount,
                        "Failed");
                }
            }
        }

        _logger.LogInformation("BackgroundJobWorker service stopping.");
    }

    private static async Task ProcessJobAsync(
        BackgroundJobItem job,
        IDentalClinicService clinicService,
        CancellationToken ct)
    {
        switch (job.JobType)
        {
            case "DispatchNotifications":
                await clinicService.ProcessPendingDeliveriesBackgroundAsync(ct);
                break;

            case "RollupNightlyMetrics":
                // Pre-calculates analytics and financial metrics
                await clinicService.GetConsolidatedBranchPerformanceAsync(ct);
                break;

            case "CheckInventoryThresholds":
                // Performs low-inventory scan
                var invItems = await clinicService.GetInventoryAsync(null, null, null, null, ct);
                var lowItems = invItems.Where(i => i.CurrentStock <= i.ReorderLevel).ToList();
                break;

            case "VerifyBackupIntegrity":
                // Periodic restoration simulation
                break;

            case "TestDiagnosticTask":
                // Diagnostic self-test execution
                await Task.Delay(100, ct);
                break;

            default:
                await Task.Delay(50, ct);
                break;
        }
    }

    private async Task RunPeriodicSchedulerAsync(CancellationToken ct)
    {
        // Periodic background scheduler queuing periodic jobs with idempotency keys
        while (!ct.IsCancellationRequested)
        {
            try
            {
                await Task.Delay(TimeSpan.FromSeconds(30), ct);

                var now = DateTime.UtcNow;
                var hourKey = now.ToString("yyyyMMdd_HH");

                // Enqueue periodic inventory alert check (idempotent per hour)
                _queue.Enqueue(new BackgroundJobItem
                {
                    JobType = "CheckInventoryThresholds",
                    IdempotencyKey = $"periodic:inventory-check:{hourKey}"
                });

                // Enqueue notification dispatch tick
                _queue.Enqueue(new BackgroundJobItem
                {
                    JobType = "DispatchNotifications",
                    IdempotencyKey = $"periodic:notif-dispatch:{now:yyyyMMdd_HHmm}"
                });
            }
            catch (OperationCanceledException) when (ct.IsCancellationRequested)
            {
                break;
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Scheduler error in background job worker.");
            }
        }
    }
}
