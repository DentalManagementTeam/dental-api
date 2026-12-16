using System.Collections.Concurrent;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;

namespace DMS.Infrastructure.Caching;

public class MemoryCacheService : ICacheService
{
    private readonly IMemoryCache _memoryCache;
    private readonly ILogger<MemoryCacheService> _logger;
    private readonly ConcurrentDictionary<string, byte> _trackedKeys = new();

    private long _hits;
    private long _misses;
    private DateTime _lastClearedAt = DateTime.UtcNow;

    // Strict safety blocklist: PHI / patient medical history / notes / charts must never be stored in common cache
    private static readonly string[] SensitiveKeyFragments =
    {
        "patient:chart", "patient:medical", "patient:encounter", "patient:diagnosis", "patient:rx", "patient:allergy"
    };

    public MemoryCacheService(IMemoryCache memoryCache, ILogger<MemoryCacheService> logger)
    {
        _memoryCache = memoryCache;
        _logger = logger;
    }

    public Task<T?> GetAsync<T>(string key, CancellationToken ct = default)
    {
        ValidateKeySafety(key);

        if (_memoryCache.TryGetValue(key, out var cachedValue) && cachedValue is T typedValue)
        {
            Interlocked.Increment(ref _hits);
            return Task.FromResult<T?>(typedValue);
        }

        Interlocked.Increment(ref _misses);
        return Task.FromResult<T?>(default);
    }

    public Task SetAsync<T>(
        string key,
        T value,
        TimeSpan? slidingExpiration = null,
        TimeSpan? absoluteExpiration = null,
        CancellationToken ct = default)
    {
        ValidateKeySafety(key);

        var options = new MemoryCacheEntryOptions
        {
            SlidingExpiration = slidingExpiration ?? TimeSpan.FromMinutes(20),
            AbsoluteExpirationRelativeToNow = absoluteExpiration ?? TimeSpan.FromHours(2),
            Priority = CacheItemPriority.Normal
        };

        options.RegisterPostEvictionCallback((evictedKey, _, _, _) =>
        {
            _trackedKeys.TryRemove(evictedKey.ToString() ?? string.Empty, out _);
        });

        _memoryCache.Set(key, value, options);
        _trackedKeys.TryAdd(key, 0);

        return Task.CompletedTask;
    }

    public async Task<T> GetOrCreateAsync<T>(
        string key,
        Func<CancellationToken, Task<T>> factory,
        TimeSpan? slidingExpiration = null,
        TimeSpan? absoluteExpiration = null,
        CancellationToken ct = default)
    {
        ValidateKeySafety(key);

        if (_memoryCache.TryGetValue(key, out var cachedValue) && cachedValue is T typedValue)
        {
            Interlocked.Increment(ref _hits);
            return typedValue;
        }

        Interlocked.Increment(ref _misses);
        var created = await factory(ct);
        await SetAsync(key, created, slidingExpiration, absoluteExpiration, ct);
        return created;
    }

    public void Remove(string key)
    {
        _memoryCache.Remove(key);
        _trackedKeys.TryRemove(key, out _);
    }

    public void RemoveByPrefix(string prefix)
    {
        var keysToRemove = _trackedKeys.Keys
            .Where(k => k.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
            .ToList();

        foreach (var key in keysToRemove)
        {
            _memoryCache.Remove(key);
            _trackedKeys.TryRemove(key, out _);
        }

        _logger.LogInformation("Invalidated {Count} cache entries with prefix '{Prefix}'", keysToRemove.Count, prefix);
    }

    public CacheStatistics GetStatistics()
    {
        return new CacheStatistics
        {
            Hits = Interlocked.Read(ref _hits),
            Misses = Interlocked.Read(ref _misses),
            ActiveKeysCount = _trackedKeys.Count,
            LastClearedAtUtc = _lastClearedAt
        };
    }

    public void Clear()
    {
        foreach (var key in _trackedKeys.Keys)
        {
            _memoryCache.Remove(key);
        }
        _trackedKeys.Clear();
        _lastClearedAt = DateTime.UtcNow;
        _logger.LogInformation("Entire application reference cache cleared.");
    }

    private static void ValidateKeySafety(string key)
    {
        var lower = key.ToLowerInvariant();
        if (SensitiveKeyFragments.Any(frag => lower.Contains(frag)))
        {
            throw new InvalidOperationException(
                $"SECURITY SAFEGUARD: Attempted to cache sensitive patient health data under key '{key}'. Sensitive patient information must not be cached across users or tenants without a dedicated encrypted store.");
        }
    }
}
