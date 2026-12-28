using DMS.Application.Common.Models;
using DMS.Application.Features.Dental;
using Microsoft.AspNetCore.Mvc;

namespace DMS.Api.Controllers;

[Route("api/v1/recalls")]
public class RecallsController : ApiControllerBase
{
    private readonly IDentalClinicService _service;

    public RecallsController(IDentalClinicService service)
    {
        _service = service;
    }

    [HttpGet("overview")]
    public async Task<ActionResult<ApiResponse<RecallOverviewSummaryDto>>> GetOverview(
        [FromQuery] string? branchId,
        CancellationToken ct)
    {
        var summary = await _service.GetRecallOverviewSummaryAsync(branchId, ct);
        return Success(summary);
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<RecallRecordDto>>>> GetRecalls(
        [FromQuery] string? branchId,
        [FromQuery] string? status,
        [FromQuery] string? recallType,
        [FromQuery] string? patientId,
        CancellationToken ct)
    {
        var list = await _service.GetRecallsAsync(branchId, status, recallType, patientId, ct);
        return Success(list);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<RecallRecordDto>>> GetRecallById(
        string id,
        CancellationToken ct)
    {
        var recall = await _service.GetRecallByIdAsync(id, ct);
        if (recall == null) return NotFoundResponse<RecallRecordDto>("Recall record not found");
        return Success(recall);
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<RecallRecordDto>>> SaveRecall(
        [FromBody] RecallRecordDto dto,
        CancellationToken ct)
    {
        var op = GetOperatorName();
        var saved = await _service.SaveRecallAsync(dto, op, ct);
        return Success(saved);
    }

    [HttpPatch("{id}/status")]
    public async Task<ActionResult<ApiResponse<RecallRecordDto>>> UpdateStatus(
        string id,
        [FromBody] UpdateRecallStatusRequestDto req,
        CancellationToken ct)
    {
        var op = GetOperatorName();
        var updated = await _service.UpdateRecallStatusAsync(id, req, op, ct);
        if (updated == null) return NotFoundResponse<RecallRecordDto>("Recall not found");
        return Success(updated);
    }

    [HttpPost("{id}/send-reminder")]
    public async Task<ActionResult<ApiResponse<RecallCommunicationLogDto>>> SendReminder(
        string id,
        [FromBody] SendRecallReminderRequestDto req,
        CancellationToken ct)
    {
        var op = req.OperatorName ?? GetOperatorName();
        var result = await _service.SendRecallReminderAsync(id, req, op, ct);
        return Success(result);
    }

    [HttpPost("run-engine")]
    public async Task<ActionResult<ApiResponse<AutomatedRecallScanResultDto>>> RunAutomatedRecallEngine(
        [FromQuery] string? branchId,
        CancellationToken ct)
    {
        var op = GetOperatorName();
        var result = await _service.RunAutomatedRecallEngineAsync(branchId, op, ct);
        return Success(result);
    }

    [HttpGet("{id}/communications")]
    public async Task<ActionResult<ApiResponse<List<RecallCommunicationLogDto>>>> GetCommunications(
        string id,
        CancellationToken ct)
    {
        var logs = await _service.GetRecallCommunicationsAsync(id, ct);
        return Success(logs);
    }

    [HttpGet("templates")]
    public async Task<ActionResult<ApiResponse<List<RecallTemplateDto>>>> GetTemplates(
        CancellationToken ct)
    {
        var templates = await _service.GetRecallTemplatesAsync(ct);
        return Success(templates);
    }

    [HttpPost("templates")]
    public async Task<ActionResult<ApiResponse<RecallTemplateDto>>> SaveTemplate(
        [FromBody] RecallTemplateDto dto,
        CancellationToken ct)
    {
        var saved = await _service.SaveRecallTemplateAsync(dto, ct);
        return Success(saved);
    }
}
