using System.Text.Json;
using DMS.Application.Common.Models;
using DMS.Application.Features.Dental;
using Microsoft.AspNetCore.Mvc;

namespace DMS.Api.Controllers;

[Route("api/v1/[controller]")]
public class PatientsController : ApiControllerBase
{
    private readonly IDentalClinicService _service;

    public PatientsController(IDentalClinicService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<PatientDto>>>> GetPatients([FromQuery] string? search, [FromQuery] string? branchId, CancellationToken ct)
    {
        var list = await _service.GetPatientsAsync(search, branchId, ct);
        return Success(list);
    }

    [HttpGet("paged")]
    public async Task<ActionResult<ApiResponse<PagedResult<PatientDto>>>> GetPagedPatients(
        [FromQuery] string? search,
        [FromQuery] string? branchId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var result = await _service.GetPagedPatientsAsync(search, branchId, page, pageSize, ct);
        return Success(result, "Patients paged result retrieved successfully.");
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<PatientDto>>> GetPatientById(string id, CancellationToken ct)
    {
        var p = await _service.GetPatientByIdAsync(id, ct);
        if (p == null) return NotFound(ApiResponse<PatientDto>.Fail("Patient not found"));
        return Success(p);
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<PatientDto>>> CreatePatient([FromBody] PatientDto dto, CancellationToken ct)
    {
        var op = GetOperatorName();
        var created = await _service.CreatePatientAsync(dto, op, ct);
        return CreatedResponse(created);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<PatientDto>>> UpdatePatient(string id, [FromBody] PatientDto dto, CancellationToken ct)
    {
        var op = GetOperatorName();
        var updated = await _service.UpdatePatientAsync(id, dto, op, ct);
        return Success(updated);
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult<object>> DeletePatient(string id, CancellationToken ct)
    {
        var op = GetOperatorName();
        var deleted = await _service.DeletePatientAsync(id, op, ct);
        if (!deleted) return NotFound(new { success = false, message = "Patient not found" });
        return Ok(new { success = true, message = "Patient record deleted successfully" });
    }

    [HttpPut("{id}/medical-history")]
    public async Task<ActionResult<ApiResponse<PatientDto>>> UpdateMedicalHistory(string id, [FromBody] UpdateMedicalHistoryDto dto, CancellationToken ct)
    {
        var op = GetOperatorName();
        var updated = await _service.UpdateMedicalHistoryAsync(id, dto, op, ct);
        return Success(updated);
    }

    // Tooth Chart
    [HttpGet("{id}/chart")]
    public async Task<ActionResult<ApiResponse<List<ToothRecordDto>>>> GetChart(string id, CancellationToken ct)
    {
        var chart = await _service.GetPatientChartAsync(id, ct);
        return Success(chart);
    }

    public class ToothFindingRequest
    {
        public int ToothNumber { get; set; }
        public ToothSurfaceFindingDto? SurfaceFinding { get; set; }
        public string GeneralCondition { get; set; } = "Healthy";
        public string Notes { get; set; } = string.Empty;
        public ToothFindingDto? Finding { get; set; }
    }

    [HttpPost("{id}/chart/findings")]
    public async Task<ActionResult<ApiResponse<ToothRecordDto>>> UpdateToothFinding(string id, [FromBody] ToothFindingRequest req, CancellationToken ct)
    {
        var op = GetOperatorName();
        var record = await _service.UpdateToothFindingAsync(id, req.ToothNumber, req.SurfaceFinding, req.GeneralCondition, req.Notes, op, req.Finding, ct);
        return Success(record);
    }

    [HttpDelete("{id}/chart/findings/{toothNumber}/{findingId}")]
    public async Task<ActionResult<ApiResponse<ToothRecordDto>>> DeleteToothFinding(string id, int toothNumber, string findingId, CancellationToken ct)
    {
        var op = GetOperatorName();
        var record = await _service.DeleteToothFindingAsync(id, toothNumber, findingId, op, ct);
        return Success(record);
    }

    public class PeriodontalRequest
    {
        public int ToothNumber { get; set; }
        public JsonElement Depths { get; set; }
    }

    [HttpPut("{id}/chart/periodontal")]
    public async Task<ActionResult<ApiResponse<ToothRecordDto>>> UpdatePeriodontal(string id, [FromBody] PeriodontalRequest req, CancellationToken ct)
    {
        var op = GetOperatorName();
        var record = await _service.UpdatePeriodontalAsync(id, req.ToothNumber, req.Depths, op, ct);
        return Success(record);
    }
}
