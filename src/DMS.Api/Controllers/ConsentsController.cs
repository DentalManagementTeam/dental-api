using DMS.Application.Common.Models;
using DMS.Application.Features.Dental;
using Microsoft.AspNetCore.Mvc;

namespace DMS.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class ConsentsController : ApiControllerBase
{
    private readonly IDentalClinicService _service;

    public ConsentsController(IDentalClinicService service)
    {
        _service = service;
    }

    /// <summary>
    /// List patient consent records with filters
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<PatientConsentRecordDto>>>> GetConsents(
        [FromQuery] string? patientId,
        [FromQuery] string? category,
        [FromQuery] string? status,
        [FromQuery] string? branchId,
        CancellationToken ct = default)
    {
        var records = await _service.GetPatientConsentsAsync(patientId, category, status, branchId, ct);
        return Success(records);
    }

    /// <summary>
    /// Get high-level compliance, retention schedules, and legal standards overview
    /// </summary>
    [HttpGet("overview")]
    public async Task<ActionResult<ApiResponse<ConsentComplianceOverviewDto>>> GetOverview(
        [FromQuery] string? branchId,
        CancellationToken ct = default)
    {
        var overview = await _service.GetConsentComplianceOverviewAsync(branchId, ct);
        return Success(overview);
    }

    /// <summary>
    /// List configurable consent form templates
    /// </summary>
    [HttpGet("templates")]
    public async Task<ActionResult<ApiResponse<List<ConsentFormTemplateDto>>>> GetTemplates(
        [FromQuery] string? category,
        [FromQuery] bool activeOnly = true,
        CancellationToken ct = default)
    {
        var templates = await _service.GetConsentTemplatesAsync(category, activeOnly, ct);
        return Success(templates);
    }

    /// <summary>
    /// Get single consent template by Key or FormCode
    /// </summary>
    [HttpGet("templates/{id}")]
    public async Task<ActionResult<ApiResponse<ConsentFormTemplateDto>>> GetTemplateById(
        string id,
        CancellationToken ct = default)
    {
        var template = await _service.GetConsentTemplateByIdAsync(id, ct);
        if (template == null) return NotFoundResponse<ConsentFormTemplateDto>("Consent template not found.");
        return Success(template);
    }

    /// <summary>
    /// Create or update a consent form template
    /// </summary>
    [HttpPost("templates")]
    public async Task<ActionResult<ApiResponse<ConsentFormTemplateDto>>> SaveTemplate(
        [FromBody] SaveConsentTemplateRequest req,
        CancellationToken ct = default)
    {
        var operatorName = Request.Headers.TryGetValue("X-Operator", out var opVal) && !string.IsNullOrWhiteSpace(opVal)
            ? opVal.ToString()
            : "Clinical Administrator";

        var saved = await _service.SaveConsentTemplateAsync(req, operatorName, ct);
        return Success(saved);
    }

    /// <summary>
    /// Get consent audit history and immutable access log
    /// </summary>
    [HttpGet("history")]
    public async Task<ActionResult<ApiResponse<List<ConsentAuditEntryDto>>>> GetAuditHistory(
        [FromQuery] string? consentRecordId,
        [FromQuery] string? patientId,
        CancellationToken ct = default)
    {
        var history = await _service.GetConsentAuditHistoryAsync(consentRecordId, patientId, ct);
        return Success(history);
    }

    /// <summary>
    /// Get a specific patient consent record with full details & signature
    /// </summary>
    [HttpGet("item/{id}")]
    public async Task<ActionResult<ApiResponse<PatientConsentRecordDto>>> GetConsentById(
        string id,
        CancellationToken ct = default)
    {
        var record = await _service.GetConsentByIdAsync(id, ct);
        if (record == null) return NotFoundResponse<PatientConsentRecordDto>("Consent record not found.");
        return Success(record);
    }

    /// <summary>
    /// Record a newly granted informed consent with digital signature
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<ApiResponse<PatientConsentRecordDto>>> CreateConsent(
        [FromBody] CreateConsentRecordRequest req,
        CancellationToken ct = default)
    {
        var operatorName = Request.Headers.TryGetValue("X-Operator", out var opVal) && !string.IsNullOrWhiteSpace(opVal)
            ? opVal.ToString()
            : (req.WitnessStaffName ?? "Dr. Rohan Wickramasinghe");

        // Stash client IP if not passed in body
        if (string.IsNullOrWhiteSpace(req.SignerIpAddress))
        {
            req.SignerIpAddress = HttpContext.Connection.RemoteIpAddress?.ToString() ?? "127.0.0.1";
        }
        if (string.IsNullOrWhiteSpace(req.SignerDeviceInfo))
        {
            req.SignerDeviceInfo = Request.Headers["User-Agent"].ToString();
        }

        var result = await _service.CreateConsentRecordAsync(req, operatorName, ct);
        return Success(result);
    }

    /// <summary>
    /// Withdraw or revoke an existing consent record
    /// </summary>
    [HttpPost("item/{id}/withdraw")]
    public async Task<ActionResult<ApiResponse<PatientConsentRecordDto>>> WithdrawConsent(
        string id,
        [FromBody] WithdrawConsentRequest req,
        CancellationToken ct = default)
    {
        var operatorName = Request.Headers.TryGetValue("X-Operator", out var opVal) && !string.IsNullOrWhiteSpace(opVal)
            ? opVal.ToString()
            : "Attending Clinician";

        var result = await _service.WithdrawConsentRecordAsync(id, req, operatorName, ct);
        if (result == null) return NotFoundResponse<PatientConsentRecordDto>("Consent record not found.");
        return Success(result);
    }

    /// <summary>
    /// Toggle legal preservation hold on a consent and health record
    /// </summary>
    [HttpPost("item/{id}/legal-hold")]
    public async Task<ActionResult<ApiResponse<PatientConsentRecordDto>>> ToggleLegalHold(
        string id,
        [FromBody] LegalHoldRequest req,
        CancellationToken ct = default)
    {
        var operatorName = Request.Headers.TryGetValue("X-Operator", out var opVal) && !string.IsNullOrWhiteSpace(opVal)
            ? opVal.ToString()
            : "Compliance Officer";

        var result = await _service.ToggleLegalHoldAsync(id, req, operatorName, ct);
        if (result == null) return NotFoundResponse<PatientConsentRecordDto>("Consent record not found.");
        return Success(result);
    }
}
