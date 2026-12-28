using DMS.Application.Common.Models;
using DMS.Application.Features.Dental;
using Microsoft.AspNetCore.Mvc;

namespace DMS.Api.Controllers;

[Route("api/v1/[controller]")]
public class AppointmentsController : ApiControllerBase
{
    private readonly IDentalClinicService _service;

    public AppointmentsController(IDentalClinicService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<AppointmentDto>>>> GetAppointments(
        [FromQuery] string? date,
        [FromQuery] string? branchId,
        [FromQuery] string? dentistId,
        [FromQuery] string? status,
        CancellationToken ct)
    {
        var appts = await _service.GetAppointmentsAsync(date, branchId, dentistId, status, ct);
        return Success(appts);
    }

    [HttpGet("paged")]
    public async Task<ActionResult<ApiResponse<PagedResult<AppointmentDto>>>> GetPagedAppointments(
        [FromQuery] string? date,
        [FromQuery] string? branchId,
        [FromQuery] string? dentistId,
        [FromQuery] string? status,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        var result = await _service.GetPagedAppointmentsAsync(date, branchId, dentistId, status, page, pageSize, ct);
        return Success(result, "Appointments paged result retrieved successfully.");
    }

    [HttpPost]
    public async Task<ActionResult<ApiResponse<AppointmentDto>>> CreateAppointment([FromBody] AppointmentDto dto, CancellationToken ct)
    {
        var op = GetOperatorName();
        var created = await _service.CreateAppointmentAsync(dto, op, ct);
        return CreatedResponse(created);
    }

    public class StatusUpdateRequest
    {
        public string Status { get; set; } = string.Empty;
    }

    [HttpPatch("{id}/status")]
    public async Task<ActionResult<ApiResponse<AppointmentDto>>> UpdateStatus(string id, [FromBody] StatusUpdateRequest req, CancellationToken ct)
    {
        var op = GetOperatorName();
        var updated = await _service.UpdateAppointmentStatusAsync(id, req.Status, op, ct);
        return Success(updated);
    }
}
