namespace DMS.Infrastructure.BackgroundJobs;

public class BackgroundJobItem
{
    public string JobId { get; set; } = Guid.NewGuid().ToString("N");
    public string IdempotencyKey { get; set; } = string.Empty;
    public string JobType { get; set; } = string.Empty;
    public string? PayloadJson { get; set; }
    public DateTime QueuedAtUtc { get; set; } = DateTime.UtcNow;
    public int AttemptCount { get; set; } = 0;
    public int MaxRetries { get; set; } = 3;
    public string Status { get; set; } = "Queued"; // Queued | Running | Completed | Failed | DiscardedDuplicate
    public string? LastError { get; set; }
    public DateTime? CompletedAtUtc { get; set; }
}

public interface IBackgroundJobQueue
{
    bool Enqueue(BackgroundJobItem job);

    ValueTask<BackgroundJobItem> DequeueAsync(CancellationToken ct);

    BackgroundQueueStatus GetStatus();
}

public class BackgroundQueueStatus
{
    public int PendingJobsCount { get; set; }
    public long TotalEnqueued { get; set; }
    public long TotalCompleted { get; set; }
    public long TotalFailed { get; set; }
    public long TotalDuplicatesPrevented { get; set; }
    public List<BackgroundJobItem> RecentJobs { get; set; } = new();
}
