using System.Collections.Concurrent;
using DMS.Application.Common.Interfaces;

namespace DMS.Infrastructure.Security;

public class LoginThrottlingService : ILoginThrottlingService
{
    private class AttemptRecord
    {
        public int Count { get; set; }
        public DateTime? LockoutEndUtc { get; set; }
        public DateTime LastAttemptUtc { get; set; }
    }

    private readonly ConcurrentDictionary<string, AttemptRecord> _attempts = new(StringComparer.OrdinalIgnoreCase);
    private readonly int _maxAttempts;
    private readonly TimeSpan _lockoutDuration;
    private readonly TimeSpan _historyWindow;

    public LoginThrottlingService(int maxAttempts = 5, int lockoutMinutes = 15)
    {
        _maxAttempts = maxAttempts;
        _lockoutDuration = TimeSpan.FromMinutes(lockoutMinutes);
        _historyWindow = TimeSpan.FromHours(1);
    }

    public bool IsLockedOut(string key, out TimeSpan? remainingLockout)
    {
        remainingLockout = null;
        if (string.IsNullOrWhiteSpace(key)) return false;

        CleanupOldEntries();

        if (_attempts.TryGetValue(key, out var record) && record.LockoutEndUtc.HasValue)
        {
            var now = DateTime.UtcNow;
            if (record.LockoutEndUtc.Value > now)
            {
                remainingLockout = record.LockoutEndUtc.Value - now;
                return true;
            }
            else
            {
                // Lockout expired, reset
                record.LockoutEndUtc = null;
                record.Count = 0;
            }
        }

        return false;
    }

    public void RecordFailedAttempt(string key)
    {
        if (string.IsNullOrWhiteSpace(key)) return;

        var now = DateTime.UtcNow;
        _attempts.AddOrUpdate(key,
            _ => new AttemptRecord
            {
                Count = 1,
                LastAttemptUtc = now
            },
            (_, existing) =>
            {
                existing.LastAttemptUtc = now;
                existing.Count++;
                if (existing.Count >= _maxAttempts)
                {
                    existing.LockoutEndUtc = now.Add(_lockoutDuration);
                }
                return existing;
            });
    }

    public void ResetAttempts(string key)
    {
        if (string.IsNullOrWhiteSpace(key)) return;
        _attempts.TryRemove(key, out _);
    }

    public int GetFailedAttempts(string key)
    {
        if (string.IsNullOrWhiteSpace(key)) return 0;
        return _attempts.TryGetValue(key, out var record) ? record.Count : 0;
    }

    private void CleanupOldEntries()
    {
        var now = DateTime.UtcNow;
        foreach (var kvp in _attempts)
        {
            if (kvp.Value.LockoutEndUtc.HasValue && kvp.Value.LockoutEndUtc.Value > now)
            {
                continue; // Still locked out
            }

            if (now - kvp.Value.LastAttemptUtc > _historyWindow)
            {
                _attempts.TryRemove(kvp.Key, out _);
            }
        }
    }
}
