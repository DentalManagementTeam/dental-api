namespace DMS.Infrastructure.Caching;

public interface ICacheService
{
    Task<T?> GetAsync<T>(string key, CancellationToken ct = default);

    Task SetAsync<T>(
        string key,
        T value,
        TimeSpan? slidingExpiration = null,
        TimeSpan? absoluteExpiration = null,
        CancellationToken ct = default);

    Task<T> GetOrCreateAsync<T>(
        string key,
        Func<CancellationToken, Task<T>> factory,
        TimeSpan? slidingExpiration = null,
        TimeSpan? absoluteExpiration = null,
        CancellationToken ct = default);

    void Remove(string key);

    void RemoveByPrefix(string prefix);

    CacheStatistics GetStatistics();

    void Clear();
}

public class CacheStatistics
{
    public long Hits { get; set; }
    public long Misses { get; set; }
    public int ActiveKeysCount { get; set; }
    public double HitRatioPercent => (Hits + Misses) > 0
        ? Math.Round((double)Hits / (Hits + Misses) * 100, 2)
        : 0.0;
    public DateTime LastClearedAtUtc { get; set; } = DateTime.UtcNow;
}
