using DMS.Application.Common.Models;
using DMS.Application.Features.Dental;
using Microsoft.AspNetCore.Mvc;

namespace DMS.Api.Controllers;

[Route("api/v1/treatmentplans")]
[Route("api/v1/treatment-plans")]
public class TreatmentPlansController : ApiControllerBase
{
    private readonly IDentalClinicService _service;

    public TreatmentPlansController(IDentalClinicService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<TreatmentPlanDto>>>> GetTreatmentPlans([FromQuery] string? patientId, CancellationToken ct)
    {
        var plans = await _service.GetTreatmentPlansAsync(patientId, ct);
        return Success(plans);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<TreatmentPlanDto>>> GetTreatmentPlanById(string id, CancellationToken ct)
    {
        var plan = await _service.GetTreatmentPlanByIdAsync(id, ct);
        if (plan == null) return NotFound(ApiResponse<TreatmentPlanDto>.Fail("Treatment plan not found"));
        return Success(plan);
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<TreatmentPlanDto>>> CreateTreatmentPlan([FromBody] TreatmentPlanDto dto, CancellationToken ct)
    {
        var op = GetOperatorName();
        var plan = await _service.CreateTreatmentPlanAsync(dto, op, ct);
        return CreatedResponse(plan);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<TreatmentPlanDto>>> UpdateTreatmentPlan(string id, [FromBody] TreatmentPlanDto dto, [FromQuery] string? changeReason, CancellationToken ct)
    {
        var op = GetOperatorName();
        var plan = await _service.UpdateTreatmentPlanAsync(id, dto, op, changeReason, ct);
        return Success(plan);
    }

    [HttpPost("{id}/approve")]
    public async Task<ActionResult<ApiResponse<TreatmentPlanDto>>> ApproveTreatmentPlan(string id, [FromBody] ApproveTreatmentPlanRequestDto req, CancellationToken ct)
    {
        var op = GetOperatorName();
        var plan = await _service.ApproveTreatmentPlanAsync(id, req, op, ct);
        return Success(plan);
    }

    [HttpPost("{id}/items/{itemId}/record-procedure")]
    public async Task<ActionResult<ApiResponse<TreatmentPlanDto>>> RecordProcedure(string id, string itemId, [FromBody] RecordProcedurePerformedRequestDto req, CancellationToken ct)
    {
        var op = GetOperatorName();
        var plan = await _service.RecordProcedurePerformedAsync(id, itemId, req, op, ct);
        return Success(plan);
    }
}
