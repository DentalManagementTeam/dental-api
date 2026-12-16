using DMS.Application.Common.Models;
using DMS.Application.Features.Dental;
using Microsoft.AspNetCore.Mvc;

namespace DMS.Api.Controllers;

[ApiController]
[Route("api/v1/ai")]
public class AiController : ApiControllerBase
{
    private readonly IDentalClinicService _clinicService;

    public AiController(IDentalClinicService clinicService)
    {
        _clinicService = clinicService;
    }

    private string GetUserRole() => GetAuthenticatedRole();

    private string GetUserId() => GetAuthenticatedUserKey();

    [HttpGet("config")]
    public async Task<ActionResult<ApiResponse<AiProviderConfigDto>>> GetConfig(CancellationToken ct = default)
    {
        var result = await _clinicService.GetAiConfigurationAsync(ct);
        return Success(result, "AI provider configuration retrieved successfully.");
    }

    [HttpPut("config")]
    public async Task<ActionResult<ApiResponse<AiProviderConfigDto>>> UpdateConfig(
        [FromBody] UpdateAiConfigPayload payload,
        CancellationToken ct = default)
    {
        var result = await _clinicService.UpdateAiConfigurationAsync(payload, GetOperatorName(), ct);
        return Success(result, "AI provider configuration updated with safeguards.");
    }

    [HttpPost("summarize-visits")]
    public async Task<ActionResult<ApiResponse<AiDraftResultDto>>> SummarizeVisits(
        [FromBody] SummarizeVisitsRequest request,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.PatientId))
        {
            return FailResponse<AiDraftResultDto>("PatientId is required.");
        }

        try
        {
            var result = await _clinicService.SummarizeVisitsAsync(request, GetUserId(), GetOperatorName(), GetUserRole(), ct);
            return Success(result, "Historical dental visits summarized in draft format.");
        }
        catch (InvalidOperationException ex)
        {
            return FailResponse<AiDraftResultDto>(ex.Message, 400);
        }
    }

    [HttpPost("draft-clinical-note")]
    public async Task<ActionResult<ApiResponse<AiDraftResultDto>>> DraftClinicalNote(
        [FromBody] DraftClinicalNoteRequest request,
        CancellationToken ct = default)
    {
        try
        {
            var result = await _clinicService.DraftClinicalNoteAsync(request, GetUserId(), GetOperatorName(), GetUserRole(), ct);
            return Success(result, "Preliminary SOAP clinical note drafted. Clinician review required.");
        }
        catch (InvalidOperationException ex)
        {
            return FailResponse<AiDraftResultDto>(ex.Message, 400);
        }
    }

    [HttpPost("summarize-report")]
    public async Task<ActionResult<ApiResponse<AiDraftResultDto>>> SummarizeReport(
        [FromBody] SummarizeDentalReportRequest request,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.ReportText))
        {
            return FailResponse<AiDraftResultDto>("ReportText is required.");
        }

        try
        {
            var result = await _clinicService.SummarizeDentalReportAsync(request, GetUserId(), GetOperatorName(), GetUserRole(), ct);
            return Success(result, "Dental report summarized with clinical advisory.");
        }
        catch (InvalidOperationException ex)
        {
            return FailResponse<AiDraftResultDto>(ex.Message, 400);
        }
    }

    [HttpPost("explain-treatment")]
    public async Task<ActionResult<ApiResponse<AiDraftResultDto>>> ExplainTreatment(
        [FromBody] GeneratePatientFriendlyExplanationRequest request,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.TreatmentTitle))
        {
            return FailResponse<AiDraftResultDto>("TreatmentTitle is required.");
        }

        try
        {
            var result = await _clinicService.GeneratePatientFriendlyExplanationAsync(request, GetUserId(), GetOperatorName(), GetUserRole(), ct);
            return Success(result, "Patient-friendly treatment guide drafted.");
        }
        catch (InvalidOperationException ex)
        {
            return FailResponse<AiDraftResultDto>(ex.Message, 400);
        }
    }

    [HttpPost("detect-missing-info")]
    public async Task<ActionResult<ApiResponse<AiDraftResultDto>>> DetectMissingInfo(
        [FromBody] DetectMissingClinicalInfoRequest request,
        CancellationToken ct = default)
    {
        try
        {
            var result = await _clinicService.DetectMissingClinicalInfoAsync(request, GetUserId(), GetOperatorName(), GetUserRole(), ct);
            return Success(result, "Clinical note documentation quality and completeness scanned.");
        }
        catch (InvalidOperationException ex)
        {
            return FailResponse<AiDraftResultDto>(ex.Message, 400);
        }
    }

    [HttpPost("admin-report-insight")]
    public async Task<ActionResult<ApiResponse<AiDraftResultDto>>> GenerateAdminInsight(
        [FromBody] GenerateAdminReportInsightRequest request,
        CancellationToken ct = default)
    {
        try
        {
            var result = await _clinicService.GenerateAdminReportInsightAsync(request, GetUserId(), GetOperatorName(), GetUserRole(), ct);
            return Success(result, "Administrative practice insight report drafted.");
        }
        catch (InvalidOperationException ex)
        {
            return FailResponse<AiDraftResultDto>(ex.Message, 400);
        }
    }

    [HttpPost("draft-recall-message")]
    public async Task<ActionResult<ApiResponse<AiDraftResultDto>>> DraftRecallMessage(
        [FromBody] DraftRecallMessageRequest request,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.PatientId))
        {
            return FailResponse<AiDraftResultDto>("PatientId is required.");
        }

        try
        {
            var result = await _clinicService.DraftRecallMessageAsync(request, GetUserId(), GetOperatorName(), GetUserRole(), ct);
            return Success(result, "Patient recall message drafted for selected communication channel.");
        }
        catch (InvalidOperationException ex)
        {
            return FailResponse<AiDraftResultDto>(ex.Message, 400);
        }
    }

    [HttpPost("search-documentation")]
    public async Task<ActionResult<ApiResponse<AiDraftResultDto>>> SearchDocumentation(
        [FromBody] SearchApprovedDocumentationRequest request,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Query))
        {
            return FailResponse<AiDraftResultDto>("Query string is required.");
        }

        try
        {
            var result = await _clinicService.SearchApprovedDocumentationAsync(request, GetUserId(), GetOperatorName(), GetUserRole(), ct);
            return Success(result, "Approved clinic documentation retrieved with citations.");
        }
        catch (InvalidOperationException ex)
        {
            return FailResponse<AiDraftResultDto>(ex.Message, 400);
        }
    }

    [HttpPost("apply-draft-to-record")]
    public async Task<ActionResult<ApiResponse<AiAuditRecordDto>>> ApplyDraftToRecord(
        [FromBody] ApplyAiDraftToRecordRequest request,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.AuditRecordId) || string.IsNullOrWhiteSpace(request.FinalClinicianContent))
        {
            return FailResponse<AiAuditRecordDto>("AuditRecordId and FinalClinicianContent are required.");
        }

        try
        {
            var result = await _clinicService.ApplyAiDraftToRecordAsync(request, GetUserId(), GetOperatorName(), GetUserRole(), ct);
            return Success(result, "Clinician review verified and applied to record with full audit entry.");
        }
        catch (InvalidOperationException ex)
        {
            return FailResponse<AiAuditRecordDto>(ex.Message, 400);
        }
    }

    [HttpGet("audit-records")]
    public async Task<ActionResult<ApiResponse<List<AiAuditRecordDto>>>> GetAiAuditRecords(
        [FromQuery] string? patientId,
        [FromQuery] string? featureKey,
        CancellationToken ct = default)
    {
        var result = await _clinicService.GetAiAuditRecordsAsync(patientId, featureKey, ct);
        return Success(result, "AI audit records retrieved successfully.");
    }

    [HttpGet("documentation-articles")]
    public async Task<ActionResult<ApiResponse<List<ClinicDocumentationArticleDto>>>> GetDocumentationArticles(
        [FromQuery] string? category,
        CancellationToken ct = default)
    {
        var result = await _clinicService.GetApprovedDocumentationArticlesAsync(category, ct);
        return Success(result, "Approved clinic documentation articles retrieved.");
    }
}
