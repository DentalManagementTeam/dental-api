using DMS.Application.Common.Models;
using DMS.Application.Features.Dental;
using Microsoft.AspNetCore.Mvc;

namespace DMS.Api.Controllers;

[Route("api/v1/[controller]")]
public class SterilizationController : ApiControllerBase
{
    private readonly IDentalClinicService _service;

    public SterilizationController(IDentalClinicService service)
    {
        _service = service;
    }

    [HttpGet("overview")]
    public async Task<ActionResult<ApiResponse<SterilizationOverviewSummaryDto>>> GetOverviewSummary(
        [FromQuery] string? branchId, CancellationToken ct)
    {
        var summary = await _service.GetSterilizationOverviewSummaryAsync(branchId, ct);
        return Success(summary);
    }

    // Cycles
    [HttpGet]
    [HttpGet("cycles")]
    public async Task<ActionResult<ApiResponse<List<SterilizationCycleDto>>>> GetSterilizationCycles(
        [FromQuery] string? branchId, CancellationToken ct)
    {
        var list = await _service.GetSterilizationCyclesAsync(branchId, ct);
        return Success(list);
    }

    [HttpPost]
    [HttpPost("cycles")]
    public async Task<ActionResult<ApiResponse<SterilizationCycleDto>>> RecordSterilizationCycle(
        [FromBody] SterilizationCycleDto dto, CancellationToken ct)
    {
        var op = GetOperatorName();
        var cycle = await _service.RecordSterilizationCycleAsync(dto, op, ct);
        return CreatedResponse(cycle);
    }

    [HttpPost("cycles/release")]
    public async Task<ActionResult<ApiResponse<SterilizationCycleDto>>> ReleaseSterilizationCycle(
        [FromBody] ReleaseSterilizationCycleRequestDto dto, CancellationToken ct)
    {
        var op = GetOperatorName();
        var cycle = await _service.ReleaseSterilizationCycleAsync(dto, op, ct);
        return Success(cycle, "Sterilization cycle successfully verified and released for clinical use.");
    }

    [HttpPost("cycles/fail")]
    public async Task<ActionResult<ApiResponse<SterilizationCycleDto>>> FailSterilizationCycle(
        [FromBody] FailSterilizationCycleRequestDto dto, CancellationToken ct)
    {
        var op = GetOperatorName();
        var cycle = await _service.FailSterilizationCycleAsync(dto, op, ct);
        return Success(cycle, "Sterilization cycle quarantined and processed load recalled.");
    }

    // Equipment & Maintenance
    [HttpGet("equipment")]
    public async Task<ActionResult<ApiResponse<List<SterilizationEquipmentDto>>>> GetEquipment(
        [FromQuery] string? branchId, CancellationToken ct)
    {
        var list = await _service.GetSterilizationEquipmentAsync(branchId, ct);
        return Success(list);
    }

    [HttpPost("equipment")]
    public async Task<ActionResult<ApiResponse<SterilizationEquipmentDto>>> SaveEquipment(
        [FromBody] SterilizationEquipmentDto dto, CancellationToken ct)
    {
        var result = await _service.SaveSterilizationEquipmentAsync(dto, ct);
        return Success(result, "Sterilization equipment profile saved.");
    }

    [HttpGet("equipment/maintenance")]
    public async Task<ActionResult<ApiResponse<List<EquipmentMaintenanceRecordDto>>>> GetMaintenanceRecords(
        [FromQuery] string? equipmentKey, CancellationToken ct)
    {
        var list = await _service.GetEquipmentMaintenanceRecordsAsync(equipmentKey, ct);
        return Success(list);
    }

    [HttpPost("equipment/maintenance")]
    public async Task<ActionResult<ApiResponse<EquipmentMaintenanceRecordDto>>> RecordMaintenance(
        [FromBody] EquipmentMaintenanceRecordDto dto, CancellationToken ct)
    {
        var op = GetOperatorName();
        var result = await _service.RecordEquipmentMaintenanceAsync(dto, op, ct);
        return CreatedResponse(result, "Equipment maintenance record logged.");
    }

    // Sets & Trays
    [HttpGet("sets")]
    public async Task<ActionResult<ApiResponse<List<InstrumentSetDto>>>> GetInstrumentSets(
        [FromQuery] string? branchId, [FromQuery] string? status, CancellationToken ct)
    {
        var list = await _service.GetInstrumentSetsAsync(branchId, status, ct);
        return Success(list);
    }

    [HttpPost("sets")]
    public async Task<ActionResult<ApiResponse<InstrumentSetDto>>> SaveInstrumentSet(
        [FromBody] InstrumentSetDto dto, CancellationToken ct)
    {
        var result = await _service.SaveInstrumentSetAsync(dto, ct);
        return Success(result, "Instrument set / cassette profile saved.");
    }

    // Individual Instruments
    [HttpGet("instruments")]
    public async Task<ActionResult<ApiResponse<List<InstrumentItemDto>>>> GetInstruments(
        [FromQuery] string? branchId, [FromQuery] string? setKey, CancellationToken ct)
    {
        var list = await _service.GetInstrumentsAsync(branchId, setKey, ct);
        return Success(list);
    }

    [HttpPost("instruments")]
    public async Task<ActionResult<ApiResponse<InstrumentItemDto>>> SaveInstrument(
        [FromBody] InstrumentItemDto dto, CancellationToken ct)
    {
        var result = await _service.SaveInstrumentAsync(dto, ct);
        return Success(result, "Instrument inventory item saved.");
    }

    // Encounter Usages & Traceability
    [HttpGet("encounter-usages")]
    public async Task<ActionResult<ApiResponse<List<InstrumentEncounterUsageDto>>>> GetEncounterUsages(
        [FromQuery] string? encounterId, [FromQuery] string? patientId, CancellationToken ct)
    {
        var list = await _service.GetInstrumentEncounterUsagesAsync(encounterId, patientId, ct);
        return Success(list);
    }

    [HttpPost("encounter-usages")]
    public async Task<ActionResult<ApiResponse<InstrumentEncounterUsageDto>>> RecordInstrumentUsage(
        [FromBody] RecordInstrumentUsageRequestDto dto, CancellationToken ct)
    {
        var op = GetOperatorName();
        var result = await _service.RecordInstrumentUsageAsync(dto, op, ct);
        return CreatedResponse(result, "Instrument set linked to patient clinical encounter.");
    }
}
