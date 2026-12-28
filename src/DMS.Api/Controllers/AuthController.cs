using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using DMS.Application.Common.Interfaces;
using DMS.Application.Common.Models;
using DMS.Application.Features.Auth;
using DMS.Application.Features.Dental;
using DMS.Application.Features.UserAccess;
using DMS.Domain.Entities;
using DMS.Infrastructure.Persistence;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DMS.Api.Controllers;

[Route("api/v1/[controller]")]
public class AuthController : ApiControllerBase
{
    private readonly ApplicationDbContext _db;
    private readonly IPasswordHasher _hasher;
    private readonly IJwtTokenService _jwtService;
    private readonly ILoginThrottlingService _throttler;
    private readonly ISecurityAuditService _auditService;
    private readonly IConfiguration _config;
    private readonly IUserAccessAdminService _userAccess;
    private readonly ILogger<AuthController> _logger;

    public AuthController(
        ApplicationDbContext db,
        IPasswordHasher hasher,
        IJwtTokenService jwtService,
        ILoginThrottlingService throttler,
        ISecurityAuditService auditService,
        IConfiguration config,
        IUserAccessAdminService userAccess,
        ILogger<AuthController> logger)
    {
        _db = db;
        _hasher = hasher;
        _jwtService = jwtService;
        _throttler = throttler;
        _auditService = auditService;
        _config = config;
        _userAccess = userAccess;
        _logger = logger;
    }

    private async Task<UserAccessDto?> LoadAccessAsync(User user, CancellationToken ct)
    {
        try
        {
            return await _userAccess.GetUserAccessAsync(user.Id, user.Role, ct);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            _logger.LogWarning("User policy access could not be loaded: {ErrorType}", ex.GetType().Name);
            _db.ChangeTracker.Clear();
            return null;
        }
    }

    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<ActionResult<ApiResponse<LoginResponseDto>>> Login([FromBody] LoginRequestDto req, CancellationToken ct)
    {
        var clientIp = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        var userAgent = Request.Headers.UserAgent.ToString();

        // 1. Abuse & Brute-Force Check (IP and Account Level)
        if (_throttler.IsLockedOut(clientIp, out var ipLockRemaining))
        {
            await _auditService.LogSecurityEventAsync("LOGIN_BLOCKED_IP_LOCKOUT", "anonymous", req.UsernameOrEmail, "Unknown",
                clientIp, userAgent, $"IP temporarily locked out. Remaining: {ipLockRemaining?.TotalMinutes:N1} minutes", false, ct);

            return StatusCode(StatusCodes.Status429TooManyRequests, ApiResponse<LoginResponseDto>.Fail(
                $"Too many failed login attempts. IP temporarily locked. Please try again in {Math.Ceiling(ipLockRemaining?.TotalMinutes ?? 15)} minutes."));
        }

        if (_throttler.IsLockedOut(req.UsernameOrEmail, out var accountLockRemaining))
        {
            await _auditService.LogSecurityEventAsync("LOGIN_BLOCKED_ACCOUNT_LOCKOUT", "anonymous", req.UsernameOrEmail, "Unknown",
                clientIp, userAgent, $"Account temporarily locked out. Remaining: {accountLockRemaining?.TotalMinutes:N1} minutes", false, ct);

            return StatusCode(StatusCodes.Status423Locked, ApiResponse<LoginResponseDto>.Fail(
                $"Account temporarily locked due to repeated failed login attempts. Please try again in {Math.Ceiling(accountLockRemaining?.TotalMinutes ?? 15)} minutes."));
        }

        // 2. Lookup user
        var normalized = req.UsernameOrEmail.Trim().ToLowerInvariant();
        var user = await _db.Users.FirstOrDefaultAsync(u => !u.IsDeleted && (u.Email.ToLower() == normalized || u.Name.ToLower() == normalized), ct);

        if (user == null || !user.IsActive)
        {
            _throttler.RecordFailedAttempt(clientIp);
            _throttler.RecordFailedAttempt(req.UsernameOrEmail);

            await _auditService.LogSecurityEventAsync("LOGIN_FAILED_UNKNOWN_USER", "unknown", req.UsernameOrEmail, "Unknown",
                clientIp, userAgent, "Failed login attempt for non-existent or inactive user", false, ct);

            return Unauthorized(ApiResponse<LoginResponseDto>.Fail("Invalid username, email, or password."));
        }

        // Check if DB entity has active lockout
        if (user.LockoutEndUtc.HasValue && user.LockoutEndUtc.Value > DateTime.UtcNow)
        {
            var remaining = user.LockoutEndUtc.Value - DateTime.UtcNow;
            return StatusCode(StatusCodes.Status423Locked, ApiResponse<LoginResponseDto>.Fail(
                $"Account locked out. Please try again in {Math.Ceiling(remaining.TotalMinutes)} minutes."));
        }

        // 3. Verify Password
        var isPasswordValid = !string.IsNullOrEmpty(user.PasswordHash) && _hasher.Verify(req.Password, user.PasswordHash);
        if (!isPasswordValid)
        {
            _throttler.RecordFailedAttempt(clientIp);
            _throttler.RecordFailedAttempt(req.UsernameOrEmail);
            user.FailedLoginAttempts++;

            if (user.FailedLoginAttempts >= 5)
            {
                user.LockoutEndUtc = DateTime.UtcNow.AddMinutes(15);
            }

            await _db.SaveChangesAsync(ct);

            await _auditService.LogSecurityEventAsync("LOGIN_FAILED_BAD_PASSWORD", user.Key, user.Name, user.Role,
                clientIp, userAgent, $"Incorrect password provided. Consecutive failures: {user.FailedLoginAttempts}", false, ct);

            return Unauthorized(ApiResponse<LoginResponseDto>.Fail("Invalid username, email, or password."));
        }

        // 4. Successful Login - Reset Lockouts
        _throttler.ResetAttempts(clientIp);
        _throttler.ResetAttempts(req.UsernameOrEmail);
        user.FailedLoginAttempts = 0;
        user.LockoutEndUtc = null;
        user.LastLoginUtc = DateTime.UtcNow;

        var permissions = GetPermissionsForRole(user.Role);
        var tokenPair = _jwtService.CreateTokens(user.Id, user.Name, user.Email, user.Name, null, new[] { user.Role }, permissions, user.Key, user.BranchId);

        // Store hashed refresh token
        user.RefreshTokenHash = HashToken(tokenPair.RefreshToken);
        user.RefreshTokenExpiresUtc = tokenPair.RefreshTokenExpiresUtc;
        await _db.SaveChangesAsync(ct);

        // 5. Set HttpOnly, Secure, SameSite=Strict Refresh Cookie
        var cookieOptions = new CookieOptions
        {
            HttpOnly = true,
            Secure = Request.IsHttps,
            SameSite = SameSiteMode.Strict,
            Expires = tokenPair.RefreshTokenExpiresUtc
        };
        Response.Cookies.Append("dentflow_refresh_token", tokenPair.RefreshToken, cookieOptions);

        // Set Anti-CSRF double-submit token
        var csrfToken = Guid.NewGuid().ToString("N");
        Response.Cookies.Append("XSRF-TOKEN", csrfToken, new CookieOptions
        {
            HttpOnly = false, // readable by client JavaScript to mirror into X-XSRF-TOKEN header
            Secure = Request.IsHttps,
            SameSite = SameSiteMode.Strict
        });

        await _auditService.LogSecurityEventAsync("LOGIN_SUCCESS", user.Key, user.Name, user.Role,
            clientIp, userAgent, "User authenticated successfully and session tokens issued", true, ct);

        var responseDto = new LoginResponseDto
        {
            AccessToken = tokenPair.AccessToken,
            RefreshToken = tokenPair.RefreshToken,
            ExpiresInSeconds = (int)(tokenPair.AccessTokenExpiresUtc - DateTime.UtcNow).TotalSeconds,
            TokenType = "Bearer",
            Permissions = permissions,
            Access = await LoadAccessAsync(user, ct),
            User = new UserDto
            {
                Id = user.Key,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role,
                AvatarUrl = user.AvatarUrl,
                BranchId = user.BranchId,
                Specialization = user.Specialization,
                LicenseNumber = user.LicenseNumber,
                Phone = user.Phone
            }
        };

        return Ok(ApiResponse<LoginResponseDto>.Ok(responseDto, "Authentication successful."));
    }

    [AllowAnonymous]
    [HttpPost("refresh")]
    public async Task<ActionResult<ApiResponse<LoginResponseDto>>> RefreshToken([FromBody] RefreshTokenRequestDto? req, CancellationToken ct)
    {
        var rawToken = req?.RefreshToken ?? Request.Cookies["dentflow_refresh_token"];
        if (string.IsNullOrWhiteSpace(rawToken))
        {
            return Unauthorized(ApiResponse<LoginResponseDto>.Fail("Refresh token is required."));
        }

        var tokenHash = HashToken(rawToken);
        var user = await _db.Users.FirstOrDefaultAsync(u => !u.IsDeleted && u.RefreshTokenHash == tokenHash, ct);

        if (user == null || user.RefreshTokenExpiresUtc == null || user.RefreshTokenExpiresUtc < DateTime.UtcNow)
        {
            return Unauthorized(ApiResponse<LoginResponseDto>.Fail("Refresh token is invalid or expired. Please log in again."));
        }

        // Single-use token rotation
        var permissions = GetPermissionsForRole(user.Role);
        var tokenPair = _jwtService.CreateTokens(user.Id, user.Name, user.Email, user.Name, null, new[] { user.Role }, permissions, user.Key, user.BranchId);

        user.RefreshTokenHash = HashToken(tokenPair.RefreshToken);
        user.RefreshTokenExpiresUtc = tokenPair.RefreshTokenExpiresUtc;
        await _db.SaveChangesAsync(ct);

        Response.Cookies.Append("dentflow_refresh_token", tokenPair.RefreshToken, new CookieOptions
        {
            HttpOnly = true,
            Secure = Request.IsHttps,
            SameSite = SameSiteMode.Strict,
            Expires = tokenPair.RefreshTokenExpiresUtc
        });

        var responseDto = new LoginResponseDto
        {
            AccessToken = tokenPair.AccessToken,
            RefreshToken = tokenPair.RefreshToken,
            ExpiresInSeconds = (int)(tokenPair.AccessTokenExpiresUtc - DateTime.UtcNow).TotalSeconds,
            TokenType = "Bearer",
            Permissions = permissions,
            Access = await LoadAccessAsync(user, ct),
            User = new UserDto
            {
                Id = user.Key,
                Name = user.Name,
                Email = user.Email,
                Role = user.Role,
                AvatarUrl = user.AvatarUrl,
                BranchId = user.BranchId,
                Specialization = user.Specialization,
                LicenseNumber = user.LicenseNumber,
                Phone = user.Phone
            }
        };

        return Ok(ApiResponse<LoginResponseDto>.Ok(responseDto, "Token refreshed successfully."));
    }

    [AllowAnonymous]
    [HttpPost("logout")]
    public async Task<ActionResult<ApiResponse<bool>>> Logout(CancellationToken ct)
    {
        var rawToken = Request.Cookies["dentflow_refresh_token"];
        if (!string.IsNullOrWhiteSpace(rawToken))
        {
            var tokenHash = HashToken(rawToken);
            var user = await _db.Users.FirstOrDefaultAsync(u => u.RefreshTokenHash == tokenHash, ct);
            if (user != null)
            {
                user.RefreshTokenHash = null;
                user.RefreshTokenExpiresUtc = null;
                await _db.SaveChangesAsync(ct);

                var clientIp = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
                await _auditService.LogSecurityEventAsync("LOGOUT", user.Key, user.Name, user.Role,
                    clientIp, Request.Headers.UserAgent.ToString(), "User logged out and session revoked", true, ct);
            }
        }

        Response.Cookies.Delete("dentflow_refresh_token");
        Response.Cookies.Delete("XSRF-TOKEN");

        return Ok(ApiResponse<bool>.Ok(true, "Successfully logged out."));
    }

    [HttpGet("me")]
    public async Task<ActionResult<ApiResponse<CurrentUserProfileDto>>> GetCurrentUser(CancellationToken ct)
    {
        var userKey = User.FindFirst("user_key")?.Value;
        var user = await _db.Users.FirstOrDefaultAsync(u => !u.IsDeleted && u.Key == userKey, ct);

        if (user == null)
        {
            return NotFound(ApiResponse<CurrentUserProfileDto>.Fail("User profile not found."));
        }

        var profile = new CurrentUserProfileDto
        {
            Id = user.Key,
            Name = user.Name,
            Email = user.Email,
            Role = user.Role,
            BranchId = user.BranchId,
            Specialization = user.Specialization,
            LicenseNumber = user.LicenseNumber,
            Permissions = GetPermissionsForRole(user.Role),
            Access = await LoadAccessAsync(user, ct)
        };

        return Ok(ApiResponse<CurrentUserProfileDto>.Ok(profile));
    }

    [HttpPost("change-password")]
    public async Task<ActionResult<ApiResponse<bool>>> ChangePassword([FromBody] ChangePasswordRequestDto req, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(req.NewPassword) || req.NewPassword.Length < 8)
        {
            return BadRequest(ApiResponse<bool>.Fail("New password must be at least 8 characters long and contain numbers and symbols."));
        }

        if (req.NewPassword != req.ConfirmPassword)
        {
            return BadRequest(ApiResponse<bool>.Fail("New password and confirmation password do not match."));
        }

        var userKey = User.FindFirst("user_key")?.Value;
        var user = await _db.Users.FirstOrDefaultAsync(u => !u.IsDeleted && u.Key == userKey, ct);
        if (user == null)
        {
            return NotFound(ApiResponse<bool>.Fail("User account not found."));
        }

        if (!string.IsNullOrEmpty(user.PasswordHash) && !_hasher.Verify(req.CurrentPassword, user.PasswordHash))
        {
            return BadRequest(ApiResponse<bool>.Fail("Current password verification failed."));
        }

        user.PasswordHash = _hasher.Hash(req.NewPassword);
        user.LastPasswordChangeUtc = DateTime.UtcNow;
        // Invalidate current refresh tokens to force re-login across devices
        user.RefreshTokenHash = null;
        user.RefreshTokenExpiresUtc = null;

        await _db.SaveChangesAsync(ct);

        var clientIp = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown";
        await _auditService.LogSecurityEventAsync("PASSWORD_CHANGED", user.Key, user.Name, user.Role,
            clientIp, Request.Headers.UserAgent.ToString(), "User password updated successfully", true, ct);

        return Ok(ApiResponse<bool>.Ok(true, "Password updated successfully. Please log in with your new password."));
    }

    private static string HashToken(string token)
    {
        using var sha = SHA256.Create();
        return Convert.ToHexString(sha.ComputeHash(Encoding.UTF8.GetBytes(token)));
    }

    private static List<string> GetPermissionsForRole(string role)
    {
        var common = new List<string> { "ViewDashboard", "ViewPatients", "ViewAppointments" };

        return role switch
        {
            "Super Administrator" or "Clinic Owner" => new List<string>
            {
                "*" // Universal access
            },
            "Branch Administrator" => new List<string>
            {
                "ViewDashboard", "ViewPatients", "EditPatients", "ViewAppointments", "ManageAppointments",
                "ViewBilling", "ManageBilling", "ViewInventory", "ManageInventory", "ViewReports", "ExportData"
            },
            "Dentist" or "Dental Surgeon" => new List<string>
            {
                "ViewDashboard", "ViewPatients", "EditPatients", "ViewAppointments", "ManageAppointments",
                "CreateEncounter", "EditEncounter", "PerformProcedure", "CreateToothFinding",
                "CreateTreatmentPlan", "CreatePrescription", "ViewImaging", "UploadImaging"
            },
            "Receptionist" or "Cashier" => new List<string>
            {
                "ViewDashboard", "ViewPatients", "CreatePatient", "ViewAppointments", "BookAppointment",
                "CheckInAppointment", "ViewBilling", "RecordPayment", "IssueReceipt"
            },
            "Pharmacist" => new List<string>
            {
                "ViewDashboard", "ViewPrescriptions", "DispensePrescription", "ViewInventory"
            },
            "Inventory Manager" => new List<string>
            {
                "ViewDashboard", "ViewInventory", "CreatePurchaseOrder", "ReceiveGoods", "StockAdjustment"
            },
            _ => common
        };
    }
}
