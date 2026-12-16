using DMS.Application.Common.Models;
using DMS.Application.Features.Dental;
using Microsoft.AspNetCore.Mvc;

namespace DMS.Api.Controllers;

[Route("api/v1/[controller]")]
public class EncountersController : ApiControllerBase
{
    private readonly IDentalClinicService _service;

    public EncountersController(IDentalClinicService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<ClinicalEncounterDto>>>> GetEncounters([FromQuery] string? patientId, CancellationToken ct)
    {
        var list = await _service.GetEncountersAsync(patientId, ct);
        return Success(list);
    }

    [HttpGet("paged")]
    public async Task<ActionResult<ApiResponse<PagedResult<ClinicalEncounterDto>>>> GetPagedEncounters(
        [FromQuery] string? patientId,
        [FromQuery] string? branchId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var result = await _service.GetPagedEncountersAsync(patientId, branchId, page, pageSize, ct);
        return Success(result, "Encounters paged result retrieved successfully.");
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<ClinicalEncounterDto>>> GetEncounterById(string id, CancellationToken ct)
    {
        var enc = await _service.GetEncounterByIdAsync(id, ct);
        if (enc == null) return NotFound(ApiResponse<ClinicalEncounterDto>.Fail("Clinical encounter not found"));
        return Success(enc);
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<ClinicalEncounterDto>>> CreateEncounter([FromBody] ClinicalEncounterDto dto, CancellationToken ct)
    {
        var op = GetOperatorName();
        var enc = await _service.CreateEncounterAsync(dto, op, ct);
        return CreatedResponse(enc);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ApiResponse<ClinicalEncounterDto>>> UpdateEncounter(string id, [FromBody] ClinicalEncounterDto dto, CancellationToken ct)
    {
        var op = GetOperatorName();
        var enc = await _service.UpdateEncounterAsync(id, dto, op, ct);
        return Success(enc);
    }

    [HttpPost("{id}/status")]
    public async Task<ActionResult<ApiResponse<ClinicalEncounterDto>>> UpdateEncounterStatus(string id, [FromBody] UpdateEncounterStatusRequestDto req, CancellationToken ct)
    {
        var op = GetOperatorName();
        var enc = await _service.UpdateEncounterStatusAsync(id, req.Status, op, ct);
        return Success(enc);
    }

    [HttpPost("{id}/link-modules")]
    public async Task<ActionResult<ApiResponse<ClinicalEncounterDto>>> LinkEncounterModules(string id, [FromBody] LinkEncounterModulesRequestDto req, CancellationToken ct)
    {
        var op = GetOperatorName();
        var enc = await _service.LinkEncounterModulesAsync(id, req, op, ct);
        return Success(enc);
    }

    public class SignEncounterRequest
    {
        public string? LicenseNumber { get; set; }
    }

    [HttpPost("{id}/sign")]
    public async Task<ActionResult<ApiResponse<ClinicalEncounterDto>>> SignEncounter(string id, [FromBody] SignEncounterRequest? req, CancellationToken ct)
    {
        var op = GetOperatorName();
        var signed = await _service.SignEncounterAsync(id, op, req?.LicenseNumber, ct);
        return Success(signed);
    }

    [HttpPost("{id}/amend")]
    public async Task<ActionResult<ApiResponse<ClinicalEncounterDto>>> AmendEncounter(string id, [FromBody] AmendEncounterRequestDto req, CancellationToken ct)
    {
        var op = GetOperatorName();
        var amended = await _service.AmendEncounterAsync(id, req.ReasonForAmendment, req.AmendedText, op, req.LicenseNumber, ct);
        return Success(amended);
    }
}
