using DMS.Application.Common.Models;
using DMS.Application.Features.Dental;
using Microsoft.AspNetCore.Mvc;

namespace DMS.Api.Controllers;

[Route("api/v1/lab-cases")]
public class LabCasesController : ApiControllerBase
{
    private readonly IDentalClinicService _service;

    public LabCasesController(IDentalClinicService service)
    {
        _service = service;
    }

    [HttpGet("overview")]
    public async Task<ActionResult<ApiResponse<LabCaseOverviewSummaryDto>>> GetOverview(
        [FromQuery] string? branchId,
        CancellationToken ct)
    {
        var summary = await _service.GetLabOverviewSummaryAsync(branchId, ct);
        return Success(summary);
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<DentalLabCaseDto>>>> GetLabCases(
        [FromQuery] string? branchId,
        [FromQuery] string? status,
        [FromQuery] string? providerId,
        [FromQuery] string? patientId,
        CancellationToken ct)
    {
        var list = await _service.GetLabCasesAsync(branchId, status, providerId, patientId, ct);
        return Success(list);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<DentalLabCaseDto>>> GetLabCaseById(
        string id,
        CancellationToken ct)
    {
        var c = await _service.GetLabCaseByIdAsync(id, ct);
        if (c == null) return NotFoundResponse<DentalLabCaseDto>("Lab case not found");
        return Success(c);
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<DentalLabCaseDto>>> SaveLabCase(
        [FromBody] DentalLabCaseDto dto,
        CancellationToken ct)
    {
        var op = GetOperatorName();
        var saved = await _service.SaveLabCaseAsync(dto, op, ct);
        return Success(saved);
    }

    [HttpPatch("{id}/status")]
    public async Task<ActionResult<ApiResponse<DentalLabCaseDto>>> UpdateStatus(
        string id,
        [FromBody] UpdateLabCaseStatusRequestDto req,
        CancellationToken ct)
    {
        var op = GetOperatorName();
        var updated = await _service.UpdateLabCaseStatusAsync(id, req, op, ct);
        return Success(updated);
    }

    [HttpGet("{id}/history")]
    public async Task<ActionResult<ApiResponse<List<LabCaseStatusHistoryDto>>>> GetHistory(
        string id,
        CancellationToken ct)
    {
        var history = await _service.GetLabCaseHistoryAsync(id, ct);
        return Success(history);
    }

    [HttpGet("{id}/communications")]
    public async Task<ActionResult<ApiResponse<List<LabCaseCommunicationDto>>>> GetCommunications(
        string id,
        CancellationToken ct)
    {
        var comms = await _service.GetLabCommunicationsAsync(id, ct);
        return Success(comms);
    }

    [HttpPost("{id}/communications")]
    public async Task<ActionResult<ApiResponse<LabCaseCommunicationDto>>> AddCommunication(
        string id,
        [FromBody] AddLabCommunicationRequestDto req,
        CancellationToken ct)
    {
        req.LabCaseId = id;
        if (string.IsNullOrWhiteSpace(req.SenderName))
            req.SenderName = GetOperatorName();

        var added = await _service.AddLabCommunicationAsync(req, ct);
        return Success(added);
    }

    [HttpGet("providers")]
    public async Task<ActionResult<ApiResponse<List<LabProviderDto>>>> GetProviders(CancellationToken ct)
    {
        var providers = await _service.GetLabProvidersAsync(ct);
        return Success(providers);
    }

    [HttpPost("providers")]
    public async Task<ActionResult<ApiResponse<LabProviderDto>>> SaveProvider(
        [FromBody] LabProviderDto dto,
        CancellationToken ct)
    {
        var saved = await _service.SaveLabProviderAsync(dto, ct);
        return Success(saved);
    }
}
