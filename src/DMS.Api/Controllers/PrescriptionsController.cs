using DMS.Application.Common.Models;
using DMS.Application.Features.Dental;
using Microsoft.AspNetCore.Mvc;

namespace DMS.Api.Controllers;

[Route("api/v1/[controller]")]
public class PrescriptionsController : ApiControllerBase
{
    private readonly IDentalClinicService _service;

    public PrescriptionsController(IDentalClinicService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<PrescriptionDto>>>> GetPrescriptions(
        [FromQuery] string? patientId,
        [FromQuery] string? encounterId,
        [FromQuery] string? status,
        CancellationToken ct)
    {
        var list = await _service.GetPrescriptionsAsync(patientId, encounterId, status, ct);
        return Success(list);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<PrescriptionDto>>> GetPrescriptionById(string id, CancellationToken ct)
    {
        var rx = await _service.GetPrescriptionByIdAsync(id, ct);
        if (rx == null) return NotFound(ApiResponse<PrescriptionDto>.Fail($"Prescription with ID '{id}' was not found."));
        return Success(rx);
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<PrescriptionDto>>> CreatePrescription([FromBody] PrescriptionDto dto, CancellationToken ct)
    {
        var op = GetOperatorName();
        var rx = await _service.CreatePrescriptionAsync(dto, op, ct);
        return CreatedResponse(rx);
    }

    [HttpPost("{id}/status")]
    public async Task<ActionResult<ApiResponse<PrescriptionDto>>> UpdateStatus(string id, [FromBody] UpdateStatusRequest req, CancellationToken ct)
    {
        var op = GetOperatorName();
        var rx = await _service.UpdatePrescriptionStatusAsync(id, req.Status, op, ct);
        if (rx == null) return NotFound(ApiResponse<PrescriptionDto>.Fail($"Prescription with ID '{id}' was not found."));
        return Success(rx, "Prescription status updated successfully.");
    }

    [HttpPost("{id}/cancel")]
    public async Task<ActionResult<ApiResponse<PrescriptionDto>>> CancelPrescription(string id, [FromBody] CancelPrescriptionRequestDto req, CancellationToken ct)
    {
        var op = GetOperatorName();
        var rx = await _service.CancelPrescriptionAsync(id, req, op, ct);
        if (rx == null) return NotFound(ApiResponse<PrescriptionDto>.Fail($"Prescription with ID '{id}' was not found."));
        return Success(rx, "Prescription cancelled successfully.");
    }

    [HttpPost("{id}/amend")]
    public async Task<ActionResult<ApiResponse<PrescriptionDto>>> AmendPrescription(string id, [FromBody] AmendPrescriptionRequestDto req, CancellationToken ct)
    {
        var op = GetOperatorName();
        var rx = await _service.AmendPrescriptionAsync(id, req, op, ct);
        if (rx == null) return NotFound(ApiResponse<PrescriptionDto>.Fail($"Prescription with ID '{id}' was not found."));
        return Success(rx, "Prescription amended successfully.");
    }

    [HttpPost("safety-check")]
    public async Task<ActionResult<ApiResponse<SafetyCheckResultDto>>> CheckSafety([FromBody] CheckPrescriptionSafetyRequestDto req, CancellationToken ct)
    {
        var result = await _service.CheckPrescriptionSafetyAsync(req, ct);
        return Success(result);
    }
}

public class UpdateStatusRequest
{
    public string Status { get; set; } = string.Empty;
}
