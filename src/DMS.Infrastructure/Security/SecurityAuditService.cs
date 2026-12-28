using System.Security.Cryptography;
using System.Text;
using DMS.Application.Common.Interfaces;
using DMS.Domain.Entities;
using DMS.Infrastructure.Persistence;
using Microsoft.Extensions.Logging;

namespace DMS.Infrastructure.Security;

public class SecurityAuditService : ISecurityAuditService
{
    private readonly ApplicationDbContext _db;
    private readonly ILogger<SecurityAuditService> _logger;

    public SecurityAuditService(ApplicationDbContext db, ILogger<SecurityAuditService> logger)
    {
        _db = db;
        _logger = logger;
    }

    public async Task LogSecurityEventAsync(
        string action,
        string userId,
        string userName,
        string userRole,
        string? ipAddress,
        string? userAgent,
        string details,
        bool isSuccess = true,
        CancellationToken ct = default)
    {
        var timestamp = DateTime.UtcNow.ToString("o");
        var correlationId = Guid.NewGuid().ToString("N");

        // Compute SHA-256 tamper-evident seal
        var rawData = $"{timestamp}|{action}|{userId}|{userName}|{userRole}|{ipAddress}|{isSuccess}|{details}";
        var seal = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(rawData)));

        var log = new AuditLog
        {
            Key = $"sec-audit-{DateTimeOffset.UtcNow.ToUnixTimeMilliseconds()}-{Random.Shared.Next(100, 999)}",
            Timestamp = timestamp,
            UserId = userId,
            UserName = userName,
            UserRole = userRole,
            Action = action,
            EntityType = "SecurityAuthentication",
            EntityId = userId,
            Details = $"[Success={isSuccess}] {details}",
            TenantId = "tenant-dentflow",
            CorrelationId = correlationId,
            IpAddress = ipAddress,
            UserAgent = userAgent,
            RecordChecksum = seal,
            IsAccessTracking = true
        };

        try
        {
            await _db.AuditLogs.AddAsync(log, ct);
            await _db.SaveChangesAsync(ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to persist security audit event to database. Falling back to structured log.");
        }

        _logger.LogInformation("SECURITY AUDIT: Action={Action} User={User} Role={Role} IP={IP} Success={Success} Details={Details}",
            action, userName, userRole, ipAddress ?? "local", isSuccess, details);
    }
}
