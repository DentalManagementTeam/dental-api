using DMS.Application.Common.Models;
using DMS.Application.Features.Dental;
using Microsoft.AspNetCore.Mvc;

namespace DMS.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class SettingsController : ApiControllerBase
{
    private readonly IDentalClinicService _service;

    public SettingsController(IDentalClinicService service)
    {
        _service = service;
    }

    /// <summary>
    /// Retrieve master clinic, clinical, financial, and system settings
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<ApiResponse<ClinicMasterSettingsDto>>> GetSettings(CancellationToken ct = default)
    {
        var settings = await _service.GetMasterSettingsAsync(GetAuthenticatedRole(), ct);
        return Success(settings);
    }

    /// <summary>
    /// Update clinic, clinical, financial, or system configuration
    /// </summary>
    [HttpPut]
    public async Task<ActionResult<ApiResponse<ClinicMasterSettingsDto>>> UpdateSettings(
        [FromBody] UpdateClinicSettingsRequest req,
        CancellationToken ct = default)
    {
        try
        {
            var updated = await _service.UpdateMasterSettingsAsync(req, GetOperatorName(), GetAuthenticatedRole(), ct);
            return Success(updated, "Clinic configuration successfully updated.");
        }
        catch (UnauthorizedAccessException ex)
        {
            return FailResponse<ClinicMasterSettingsDto>(ex.Message, 403);
        }
    }

    /// <summary>
    /// Trigger an automated or on-demand database backup
    /// </summary>
    [HttpPost("backup")]
    public async Task<ActionResult<ApiResponse<TriggerBackupResultDto>>> TriggerBackup(CancellationToken ct = default)
    {
        try
        {
            var result = await _service.TriggerSystemBackupAsync(GetOperatorName(), GetAuthenticatedRole(), ct);
            return Success(result, "Backup completed successfully.");
        }
        catch (UnauthorizedAccessException ex)
        {
            return FailResponse<TriggerBackupResultDto>(ex.Message, 403);
        }
    }

    /// <summary>
    /// Test backup restoration integrity and verify snapshots
    /// </summary>
    [HttpPost("backup/test-restoration")]
    public async Task<ActionResult<ApiResponse<BackupRestorationTestResultDto>>> TestBackupRestoration(
        [FromQuery] string? backupId,
        CancellationToken ct = default)
    {
        try
        {
            var result = await _service.TestBackupRestorationAsync(backupId ?? string.Empty, GetOperatorName(), GetAuthenticatedRole(), ct);
            return Success(result, "Backup restoration integrity test completed successfully.");
        }
        catch (UnauthorizedAccessException ex)
        {
            return FailResponse<BackupRestorationTestResultDto>(ex.Message, 403);
        }
    }
}
