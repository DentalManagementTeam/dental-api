using DMS.Application.Common.Models;
using DMS.Application.Features.Dental;
using Microsoft.AspNetCore.Mvc;

namespace DMS.Api.Controllers;

[Route("api/v1/[controller]")]
public class DentistsController : ApiControllerBase
{
    private readonly IDentalClinicService _service;

    public DentistsController(IDentalClinicService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<DentistProfileDto>>>> GetDentists(
        [FromQuery] string? branchId,
        [FromQuery] string? specialization,
        [FromQuery] bool activeOnly = true,
        CancellationToken ct = default)
    {
        var list = await _service.GetDentistProfilesAsync(branchId, specialization, activeOnly, ct);
        return Success(list);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ApiResponse<DentistProfileDto>>> GetDentistById(string id, CancellationToken ct = default)
    {
        var dentist = await _service.GetDentistProfileByIdAsync(id, ct);
        if (dentist == null)
            return NotFound(ApiResponse<DentistProfileDto>.Fail("Dentist profile not found"));

        return Success(dentist);
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<DentistProfileDto>>> SaveDentist(
        [FromBody] CreateOrUpdateDentistProfileDto dto,
        [FromHeader(Name = "X-Operator-Name")] string? operatorName,
        CancellationToken ct = default)
    {
        var op = !string.IsNullOrWhiteSpace(operatorName) ? operatorName : "Clinical Administrator";
        var result = await _service.SaveDentistProfileAsync(dto, op, ct);
        return Success(result);
    }

    [HttpPatch("{id}/availability")]
    public async Task<ActionResult<ApiResponse<DentistProfileDto>>> UpdateAvailability(
        string id,
        [FromBody] UpdateDentistAvailabilityDto req,
        [FromHeader(Name = "X-Operator-Name")] string? operatorName,
        CancellationToken ct = default)
    {
        var op = !string.IsNullOrWhiteSpace(operatorName) ? operatorName : "Clinical Administrator";
        var result = await _service.UpdateDentistAvailabilityAsync(id, req, op, ct);
        if (result == null)
            return NotFound(ApiResponse<DentistProfileDto>.Fail("Dentist profile not found"));

        return Success(result);
    }
}
