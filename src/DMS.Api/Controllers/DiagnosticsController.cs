using DMS.Application.Common.Models;
using DMS.Application.Features.Dental;
using DMS.Infrastructure.BackgroundJobs;
using DMS.Infrastructure.Caching;
using DMS.Infrastructure.Diagnostics;
using DMS.Infrastructure.Persistence;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DMS.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class DiagnosticsController : ApiControllerBase
{
    private readonly IPerformanceMonitor _monitor;
    private readonly ICacheService _cacheService;
    private readonly IBackgroundJobQueue _jobQueue;
    private readonly ApplicationDbContext _db;

    public DiagnosticsController(
        IPerformanceMonitor monitor,
        ICacheService cacheService,
        IBackgroundJobQueue jobQueue,
        ApplicationDbContext db)
    {
        _monitor = monitor;
        _cacheService = cacheService;
        _jobQueue = jobQueue;
        _db = db;
    }

    [HttpGet("performance")]
    public ActionResult<ApiResponse<SystemPerformanceMetricsDto>> GetPerformanceMetrics()
    {
        var metrics = _monitor.GetMetrics(_cacheService, _jobQueue);
        return Success(metrics, "Real-time system performance & telemetry metrics retrieved.");
    }

    [HttpGet("health")]
    public async Task<ActionResult<ApiResponse<object>>> GetDetailedHealth(CancellationToken ct = default)
    {
        bool dbConnected = false;
        long dbLatencyMs = 0;
        try
        {
            var sw = System.Diagnostics.Stopwatch.StartNew();
            dbConnected = await _db.Database.CanConnectAsync(ct);
            sw.Stop();
            dbLatencyMs = sw.ElapsedMilliseconds;
        }
        catch
        {
            dbConnected = false;
        }

        var cacheStats = _cacheService.GetStatistics();
        var queueStatus = _jobQueue.GetStatus();
        var telemetry = _monitor.GetTelemetry();

        var healthReport = new
        {
            Status = dbConnected ? "Healthy" : "Degraded",
            Timestamp = DateTime.UtcNow,
            Components = new
            {
                Database = new
                {
                    Status = dbConnected ? "Healthy" : "Unhealthy",
                    LatencyMs = dbLatencyMs,
                    Provider = "Microsoft SQL Server",
                    DatabaseName = "DentFlowDb"
                },
                SafeCacheEngine = new
                {
                    Status = "Healthy",
                    ActiveKeys = cacheStats.ActiveKeysCount,
                    HitRatioPercent = cacheStats.HitRatioPercent,
                    TotalHits = cacheStats.Hits,
                    TotalMisses = cacheStats.Misses
                },
                BackgroundJobQueue = new
                {
                    Status = "Healthy",
                    PendingJobs = queueStatus.PendingJobsCount,
                    TotalEnqueued = queueStatus.TotalEnqueued,
                    TotalCompleted = queueStatus.TotalCompleted,
                    DuplicatesPrevented = queueStatus.TotalDuplicatesPrevented
                },
                Telemetry = new
                {
                    TotalRequests = telemetry.TotalRequests,
                    SlowRequests = telemetry.SlowRequestsCount,
                    TotalErrors = telemetry.TotalErrors,
                    AvgLatencyMs = telemetry.AverageLatencyMs
                }
            }
        };

        return Success<object>(healthReport, "Diagnostic system health report generated.");
    }

    [HttpPost("cache/clear")]
    public ActionResult<ApiResponse<CacheStatisticsDto>> ClearCache()
    {
        var operatorName = GetOperatorName();
        _cacheService.Clear();
        var stats = _cacheService.GetStatistics();
        return Success(new CacheStatisticsDto
        {
            Hits = stats.Hits,
            Misses = stats.Misses,
            ActiveKeysCount = stats.ActiveKeysCount,
            HitRatioPercent = stats.HitRatioPercent,
            LastClearedAt = stats.LastClearedAtUtc.ToString("o")
        }, $"Reference cache successfully purged by {operatorName}.");
    }

    public class EnqueueTestJobRequest
    {
        public string? JobType { get; set; } = "TestDiagnosticTask";
        public string? IdempotencyKey { get; set; }
    }

    [HttpPost("test-job")]
    public ActionResult<ApiResponse<object>> EnqueueTestJob([FromBody] EnqueueTestJobRequest req)
    {
        var key = string.IsNullOrWhiteSpace(req.IdempotencyKey)
            ? $"test:{DateTime.UtcNow:yyyyMMdd_HHmmss}"
            : req.IdempotencyKey;

        var job = new BackgroundJobItem
        {
            JobType = req.JobType ?? "TestDiagnosticTask",
            IdempotencyKey = key,
            PayloadJson = "{\"Source\":\"DiagnosticsController\",\"RequestedBy\":\"" + GetOperatorName() + "\"}"
        };

        var enqueued = _jobQueue.Enqueue(job);
        if (!enqueued)
        {
            return FailResponse<object>(
                $"DUPLICATE PREVENTED: Job with idempotency key '{key}' was rejected because an identical job is already running or enqueued recently.",
                409);
        }

        return Success<object>(new
        {
            job.JobId,
            job.JobType,
            job.IdempotencyKey,
            job.Status,
            job.QueuedAtUtc
        }, "Background job enqueued successfully with duplicate prevention guard.");
    }
}
