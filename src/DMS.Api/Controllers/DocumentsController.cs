using DMS.Application.Common.Models;
using DMS.Application.Features.Dental;
using Microsoft.AspNetCore.Mvc;

namespace DMS.Api.Controllers;

[Route("api/v1/[controller]")]
public class DocumentsController : ApiControllerBase
{
    private readonly IDentalClinicService _service;

    public DocumentsController(IDentalClinicService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<ClinicalDocumentDto>>>> GetDocuments(
        [FromQuery] string? patientId,
        [FromQuery] string? category,
        [FromQuery] string? modality,
        [FromQuery] int? toothNumber,
        [FromQuery] string? encounterId,
        CancellationToken ct)
    {
        var list = await _service.GetDocumentsAsync(patientId, category, modality, toothNumber, encounterId, ct);
        return Success(list);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<ClinicalDocumentDto>>> GetDocumentById(string id, CancellationToken ct)
    {
        var doc = await _service.GetDocumentByIdAsync(id, ct);
        if (doc == null)
            return NotFoundResponse<ClinicalDocumentDto>($"Document '{id}' not found.");
        return Success(doc);
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<ClinicalDocumentDto>>> AddDocument([FromBody] ClinicalDocumentDto dto, CancellationToken ct)
    {
        var op = GetOperatorName();
        var doc = await _service.AddDocumentAsync(dto, op, ct);
        return CreatedResponse(doc);
    }

    [HttpPost("upload")]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<ApiResponse<ClinicalDocumentDto>>> UploadDocument(
        [FromForm] IFormFile file,
        [FromForm] string patientId,
        [FromForm] string title,
        [FromForm] string category,
        [FromForm] string? modality,
        [FromForm] int? toothNumber,
        [FromForm] string? toothNumbersJson,
        [FromForm] string? encounterId,
        [FromForm] string? procedureId,
        [FromForm] string? treatmentPlanId,
        [FromForm] string? captureDate,
        [FromForm] string? notes,
        CancellationToken ct)
    {
        if (file == null || file.Length == 0)
            return FailResponse<ClinicalDocumentDto>("No file was provided for upload.");

        var op = GetOperatorName();
        var role = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value ?? "Dentist";

        var toothNumbers = new List<int>();
        if (!string.IsNullOrWhiteSpace(toothNumbersJson))
        {
            try { toothNumbers = System.Text.Json.JsonSerializer.Deserialize<List<int>>(toothNumbersJson) ?? new(); }
            catch { }
        }

        var metadata = new UploadDocumentRequestDto
        {
            PatientId = patientId,
            Title = title,
            Category = category,
            Modality = modality,
            ToothNumber = toothNumber,
            ToothNumbers = toothNumbers,
            EncounterId = encounterId,
            ProcedureId = procedureId,
            TreatmentPlanId = treatmentPlanId,
            CaptureDate = captureDate,
            Notes = notes
        };

        using var stream = file.OpenReadStream();
        var result = await _service.UploadDocumentFileAsync(stream, file.FileName, file.ContentType, metadata, op, role, ct);
        return CreatedResponse(result);
    }

    [HttpPost("{id}/annotations")]
    public async Task<ActionResult<ApiResponse<ClinicalDocumentDto>>> SaveAnnotations(
        string id,
        [FromBody] UpdateAnnotationsRequestDto req,
        CancellationToken ct)
    {
        var op = GetOperatorName();
        var doc = await _service.SaveAnnotationsAsync(id, req.Annotations, op, ct);
        if (doc == null)
            return NotFoundResponse<ClinicalDocumentDto>($"Document '{id}' not found.");
        return Success(doc);
    }

    [HttpPost("{id}/versions")]
    [Consumes("multipart/form-data")]
    public async Task<ActionResult<ApiResponse<ClinicalDocumentDto>>> AddVersion(
        string id,
        [FromForm] IFormFile file,
        [FromForm] string? changeNotes,
        CancellationToken ct)
    {
        if (file == null || file.Length == 0)
            return FailResponse<ClinicalDocumentDto>("No file was provided for the new version.");

        var op = GetOperatorName();
        using var stream = file.OpenReadStream();
        var doc = await _service.AddDocumentVersionAsync(id, stream, file.FileName, file.ContentType, changeNotes ?? "Document revision update", op, ct);
        if (doc == null)
            return NotFoundResponse<ClinicalDocumentDto>($"Document '{id}' not found.");
        return Success(doc);
    }

    [HttpPost("{id}/token")]
    public async Task<ActionResult<ApiResponse<GenerateDownloadTokenResponseDto>>> GenerateToken(
        string id,
        [FromQuery] int expiryMinutes = 60,
        CancellationToken ct = default)
    {
        var res = await _service.GenerateDownloadTokenAsync(id, expiryMinutes, ct);
        if (res == null)
            return NotFoundResponse<GenerateDownloadTokenResponseDto>($"Document '{id}' not found.");
        return Success(res);
    }

    [HttpGet("{id}/file")]
    public async Task<IActionResult> GetFile(string id, [FromQuery] string? token, CancellationToken ct)
    {
        try
        {
            var (stream, contentType, fileName) = await _service.GetDocumentStreamAsync(id, token, ct);
            if (stream == null)
            {
                // Fallback: check if the document has a mock/external URL
                var doc = await _service.GetDocumentByIdAsync(id, ct);
                if (doc != null && !string.IsNullOrWhiteSpace(doc.Url) && !doc.Url.Contains("/file"))
                {
                    return Redirect(doc.Url);
                }
                return NotFound("Clinical document file not found on disk.");
            }

            return File(stream, contentType ?? "application/octet-stream", fileName, enableRangeProcessing: true);
        }
        catch (UnauthorizedAccessException ex)
        {
            return Unauthorized(new { message = ex.Message });
        }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<ApiResponse<bool>>> DeleteDocument(string id, CancellationToken ct)
    {
        var op = GetOperatorName();
        var deleted = await _service.DeleteDocumentAsync(id, op, ct);
        if (!deleted)
            return NotFoundResponse<bool>($"Document '{id}' not found.");
        return Success(true);
    }
}
