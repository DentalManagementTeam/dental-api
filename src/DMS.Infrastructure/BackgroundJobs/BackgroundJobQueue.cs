using System.Collections.Concurrent;
using System.Threading.Channels;
using Microsoft.Extensions.Logging;

namespace DMS.Infrastructure.BackgroundJobs;

public class BackgroundJobQueue : IBackgroundJobQueue
{
    private readonly Channel<BackgroundJobItem> _channel;
    private readonly ILogger<BackgroundJobQueue> _logger;

    // Idempotency tracking: active or recently queued keys with expiration timestamp
    private readonly ConcurrentDictionary<string, DateTime> _idempotencyKeys = new();
    private readonly ConcurrentQueue<BackgroundJobItem> _recentHistory = new();

    private long _totalEnqueued;
    private long _totalCompleted;
    private long _totalFailed;
    private long _totalDuplicatesPrevented;

    public BackgroundJobQueue(ILogger<BackgroundJobQueue> logger, int capacity = 1000)
    {
        _logger = logger;
        var options = new BoundedChannelOptions(capacity)
        {
            FullMode = BoundedChannelFullMode.Wait
        };
        _channel = Channel.CreateBounded<BackgroundJobItem>(options);
    }

    public bool Enqueue(BackgroundJobItem job)
    {
        if (string.IsNullOrWhiteSpace(job.IdempotencyKey))
        {
            job.IdempotencyKey = $"{job.JobType}:{job.JobId}";
        }

        // Clean expired idempotency keys (> 30 mins old)
        var now = DateTime.UtcNow;
        foreach (var entry in _idempotencyKeys)
        {
            if (entry.Value < now)
            {
                _idempotencyKeys.TryRemove(entry.Key, out _);
            }
        }

        // Deduplication check: if key already exists within valid window, prevent duplicate job effect!
        if (!_idempotencyKeys.TryAdd(job.IdempotencyKey, now.AddMinutes(30)))
        {
            Interlocked.Increment(ref _totalDuplicatesPrevented);
            _logger.LogWarning(
                "DUPLICATE JOB PREVENTED: Background job of type '{JobType}' with IdempotencyKey '{IdempotencyKey}' was rejected as duplicate.",
                job.JobType, job.IdempotencyKey);
            return false;
        }

        if (!_channel.Writer.TryWrite(job))
        {
            _idempotencyKeys.TryRemove(job.IdempotencyKey, out _);
            _logger.LogError("Failed to write job '{JobType}' to background channel (capacity reached)", job.JobType);
            return false;
        }

        Interlocked.Increment(ref _totalEnqueued);
        RecordHistory(job);

        _logger.LogInformation(
            "Enqueued background job '{JobType}' [ID: {JobId}, Key: {IdempotencyKey}]",
            job.JobType, job.JobId, job.IdempotencyKey);
        return true;
    }

    public ValueTask<BackgroundJobItem> DequeueAsync(CancellationToken ct)
    {
        return _channel.Reader.ReadAsync(ct);
    }

    public void MarkCompleted(BackgroundJobItem job)
    {
        Interlocked.Increment(ref _totalCompleted);
        job.Status = "Completed";
        job.CompletedAtUtc = DateTime.UtcNow;
    }

    public void MarkFailed(BackgroundJobItem job, string error)
    {
        Interlocked.Increment(ref _totalFailed);
        job.Status = "Failed";
        job.LastError = error;
        job.CompletedAtUtc = DateTime.UtcNow;
    }

    private void RecordHistory(BackgroundJobItem job)
    {
        _recentHistory.Enqueue(job);
        while (_recentHistory.Count > 50)
        {
            _recentHistory.TryDequeue(out _);
        }
    }

    public BackgroundQueueStatus GetStatus()
    {
        return new BackgroundQueueStatus
        {
            PendingJobsCount = _channel.Reader.Count,
            TotalEnqueued = Interlocked.Read(ref _totalEnqueued),
            TotalCompleted = Interlocked.Read(ref _totalCompleted),
            TotalFailed = Interlocked.Read(ref _totalFailed),
            TotalDuplicatesPrevented = Interlocked.Read(ref _totalDuplicatesPrevented),
            RecentJobs = _recentHistory.ToList()
        };
    }
}
