namespace DMS.Application.Common.Interfaces;

/// <summary>
/// Provides authenticated encryption at rest for sensitive patient PII and clinical notes (AES-256-GCM).
/// </summary>
public interface IFieldEncryptionService
{
    string Encrypt(string plainText);
    string Decrypt(string cipherText);
    bool TryDecrypt(string cipherText, out string plainText);
}

/// <summary>
/// Tracks failed authentication attempts, enforces progressive delays, and account/IP lockouts.
/// </summary>
public interface ILoginThrottlingService
{
    bool IsLockedOut(string key, out TimeSpan? remainingLockout);
    void RecordFailedAttempt(string key);
    void ResetAttempts(string key);
    int GetFailedAttempts(string key);
}

/// <summary>
/// Validates uploaded files for acceptable extensions, binary magic bytes (signatures), and directory traversal defenses.
/// </summary>
public interface ISecureFileValidator
{
    (bool IsValid, string? ErrorMessage) ValidateFile(Stream stream, string fileName, string declaredContentType, long fileSizeBytes);
}

/// <summary>
/// Inspects uploaded byte streams for malicious embedded scripts, executables, and virus signatures (e.g. EICAR).
/// </summary>
public interface IMalwareScanner
{
    Task<(bool IsClean, string? ThreatName)> ScanStreamAsync(Stream stream, string fileName, CancellationToken ct = default);
}

/// <summary>
/// High-priority security audit service for tracking logins, privilege elevations, failed attempts, and data exports.
/// </summary>
public interface ISecurityAuditService
{
    Task LogSecurityEventAsync(string action, string userId, string userName, string userRole, string? ipAddress, string? userAgent, string details, bool isSuccess = true, CancellationToken ct = default);
}
