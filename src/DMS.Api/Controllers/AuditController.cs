using DMS.Application.Common.Models;
using DMS.Application.Features.Dental;
using Microsoft.AspNetCore.Mvc;

namespace DMS.Api.Controllers;

[ApiController]
[Route("api/v1/audit")]
public class AuditController : ApiControllerBase
{
    private readonly IDentalClinicService _clinicService;

    public AuditController(IDentalClinicService clinicService)
    {
        _clinicService = clinicService;
    }

    private string GetUserRole() => GetAuthenticatedRole();

    private string GetUserId() => GetAuthenticatedUserKey();

    private string? GetClientIp()
    {
        return HttpContext.Connection.RemoteIpAddress?.ToString();
    }

    private string? GetClientUserAgent()
    {
        return Request.Headers["User-Agent"].FirstOrDefault();
    }

    [HttpGet]
    [HttpGet("logs")]
    public async Task<ActionResult<ApiResponse<AuditPagedResultDto<AuditLogEntryDto>>>> GetAuditLogs(
        [FromQuery] AuditFilterDto filter,
        CancellationToken ct = default)
    {
        var result = await _clinicService.GetAuditTrailLogsAsync(filter, ct);
        return Success(result, "Audit trail logs retrieved successfully.");
    }

    [HttpPost("log")]
    public async Task<ActionResult<ApiResponse<AuditLogEntryDto>>> RecordAuditLog(
        [FromBody] CreateAuditLogRequest request,
        CancellationToken ct = default)
    {
        var result = await _clinicService.RecordAuditLogAsync(
            request,
            GetUserId(),
            GetOperatorName(),
            GetUserRole(),
            GetClientIp(),
            GetClientUserAgent(),
            ct);

        return CreatedResponse(result, "Audit log entry recorded and sealed successfully.");
    }

    [HttpPost("track-access")]
    public async Task<ActionResult<ApiResponse<AuditLogEntryDto>>> TrackSensitiveAccess(
        [FromBody] TrackSensitiveAccessRequest request,
        CancellationToken ct = default)
    {
        var result = await _clinicService.TrackSensitiveAccessAsync(
            request,
            GetUserId(),
            GetOperatorName(),
            GetUserRole(),
            GetClientIp(),
            GetClientUserAgent(),
            ct);

        return CreatedResponse(result, "Sensitive record access tracked and cryptographically logged.");
    }

    [HttpPost("amend-note")]
    public async Task<ActionResult<ApiResponse<ClinicalNoteAmendmentDto>>> AmendClinicalNote(
        [FromBody] AmendClinicalNoteRequest request,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.EncounterId) || string.IsNullOrWhiteSpace(request.AmendedContent) || string.IsNullOrWhiteSpace(request.AmendmentReason))
        {
            return FailResponse<ClinicalNoteAmendmentDto>("EncounterId, AmendedContent, and AmendmentReason are required.");
        }

        try
        {
            var result = await _clinicService.AmendClinicalNoteAsync(
                request,
                GetUserId(),
                GetOperatorName(),
                GetUserRole(),
                ct);

            return CreatedResponse(result, "Clinical note amended and immutable audit record appended.");
        }
        catch (InvalidOperationException ex)
        {
            return FailResponse<ClinicalNoteAmendmentDto>(ex.Message, 400);
        }
    }

    [HttpGet("notes/{noteId}/amendments")]
    public async Task<ActionResult<ApiResponse<List<ClinicalNoteAmendmentDto>>>> GetNoteAmendments(
        string noteId,
        CancellationToken ct = default)
    {
        var result = await _clinicService.GetClinicalNoteAmendmentsAsync(noteId, ct);
        return Success(result, "Clinical note amendments retrieved successfully.");
    }

    [HttpPost("reverse-payment")]
    public async Task<ActionResult<ApiResponse<PaymentReversalDto>>> ReversePayment(
        [FromBody] ReversePaymentRequest request,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.PaymentId) || string.IsNullOrWhiteSpace(request.Reason))
        {
            return FailResponse<PaymentReversalDto>("PaymentId and Reason are required.");
        }

        try
        {
            var result = await _clinicService.ReversePaymentAsync(
                request,
                GetUserId(),
                GetOperatorName(),
                GetUserRole(),
                ct);

            return CreatedResponse(result, "Payment reversed and immutable reversal record created.");
        }
        catch (InvalidOperationException ex)
        {
            return FailResponse<PaymentReversalDto>(ex.Message, 400);
        }
    }

    [HttpGet("reversals")]
    public async Task<ActionResult<ApiResponse<List<PaymentReversalDto>>>> GetPaymentReversals(
        [FromQuery] string? paymentId,
        [FromQuery] string? patientId,
        CancellationToken ct = default)
    {
        var result = await _clinicService.GetPaymentReversalsAsync(paymentId, patientId, ct);
        return Success(result, "Payment reversals retrieved successfully.");
    }

    [HttpPost("void-invoice")]
    public async Task<ActionResult<ApiResponse<InvoiceVoidRecordDto>>> VoidInvoice(
        [FromBody] VoidInvoiceRequest request,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.InvoiceId) || string.IsNullOrWhiteSpace(request.VoidReason))
        {
            return FailResponse<InvoiceVoidRecordDto>("InvoiceId and VoidReason are required.");
        }

        try
        {
            var result = await _clinicService.VoidInvoiceAsync(
                request,
                GetUserId(),
                GetOperatorName(),
                GetUserRole(),
                ct);

            return CreatedResponse(result, "Invoice voided and immutable void record registered.");
        }
        catch (InvalidOperationException ex)
        {
            return FailResponse<InvoiceVoidRecordDto>(ex.Message, 400);
        }
    }

    [HttpGet("void-records")]
    public async Task<ActionResult<ApiResponse<List<InvoiceVoidRecordDto>>>> GetInvoiceVoidRecords(
        [FromQuery] string? invoiceId,
        [FromQuery] string? patientId,
        CancellationToken ct = default)
    {
        var result = await _clinicService.GetInvoiceVoidRecordsAsync(invoiceId, patientId, ct);
        return Success(result, "Invoice void records retrieved successfully.");
    }

    [HttpGet("integrity-check")]
    public async Task<ActionResult<ApiResponse<IntegrityCheckResultDto>>> CheckIntegrity(CancellationToken ct = default)
    {
        var result = await _clinicService.VerifyRecordIntegrityAsync(ct);
        return Success(result, "Cryptographic ledger seal and record integrity scan completed.");
    }
}
