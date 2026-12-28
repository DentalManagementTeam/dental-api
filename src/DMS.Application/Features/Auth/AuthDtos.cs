using DMS.Application.Features.Dental;
using DMS.Application.Features.UserAccess;

namespace DMS.Application.Features.Auth;

public class LoginRequestDto
{
    public string UsernameOrEmail { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public bool RememberMe { get; set; } = false;
}

public class LoginResponseDto
{
    public string AccessToken { get; set; } = string.Empty;
    public string? RefreshToken { get; set; }
    public int ExpiresInSeconds { get; set; }
    public string TokenType { get; set; } = "Bearer";
    public UserDto User { get; set; } = null!;
    public List<string> Permissions { get; set; } = new();
    public UserAccessDto? Access { get; set; }
}

public class RefreshTokenRequestDto
{
    public string? RefreshToken { get; set; }
}

public class CurrentUserProfileDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public string BranchId { get; set; } = string.Empty;
    public string? Specialization { get; set; }
    public string? LicenseNumber { get; set; }
    public List<string> Permissions { get; set; } = new();
    public UserAccessDto? Access { get; set; }
}

public class ChangePasswordRequestDto
{
    public string CurrentPassword { get; set; } = string.Empty;
    public string NewPassword { get; set; } = string.Empty;
    public string ConfirmPassword { get; set; } = string.Empty;
}

public class DataExportRequestDto
{
    public string ExportFormat { get; set; } = "CSV"; // CSV, JSON, PDF
    public string Module { get; set; } = "Patients"; // Patients, FinancialLedger, AuditLogs, Appointments
    public string Reason { get; set; } = string.Empty;
    public string? FilterCriteria { get; set; }
}

public class DataExportResponseDto
{
    public string ExportId { get; set; } = string.Empty;
    public string Format { get; set; } = "CSV";
    public string Module { get; set; } = string.Empty;
    public int RecordCount { get; set; }
    public string ExportedAt { get; set; } = string.Empty;
    public string ChecksumSha256 { get; set; } = string.Empty;
    public string DownloadContentBase64 { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
}
