using DMS.Application.Common.Models;
using DMS.Application.Features.Dental;
using Microsoft.AspNetCore.Mvc;

namespace DMS.Api.Controllers;

[Route("api/v1/check-ins")]
public class CheckInsController : ApiControllerBase
{
    private readonly ICheckInService _checkIns;

    public CheckInsController(ICheckInService checkIns)
    {
        _checkIns = checkIns;
    }

    [HttpPost("from-appointment")]
    public async Task<ActionResult<ApiResponse<AppointmentDto>>> FromAppointment([FromBody] CheckInArrivalRequest request, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(request.AppointmentId))
        {
            return BadRequest(ApiResponse<AppointmentDto>.Fail("Appointment is required."));
        }

        try
        {
            var updated = await _checkIns.ArriveAsync(request.AppointmentId, new BoardStatusRequest
            {
                Status = "Checked In",
                IncidentId = request.IncidentId,
                NewCase = request.NewCase,
                Reason = request.Notes
            }, GetOperatorName(), ct);
            return Success(updated, "Patient checked in.");
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiResponse<AppointmentDto>.Fail(ex.Message));
        }
    }

    [HttpPost("walk-in")]
    public async Task<ActionResult<ApiResponse<CheckInHeaderDto>>> WalkIn([FromBody] CheckInArrivalRequest request, CancellationToken ct)
    {
        try
        {
            return CreatedResponse(await _checkIns.WalkInAsync(request, GetOperatorName(), ct), "Walk-in checked in.");
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiResponse<CheckInHeaderDto>.Fail(ex.Message));
        }
    }

    [HttpPost("{checkInKey}/check-out")]
    public async Task<ActionResult<ApiResponse<CheckInHeaderDto>>> CheckOut(string checkInKey, CancellationToken ct)
    {
        try
        {
            return Success(await _checkIns.CheckOutAsync(checkInKey, ct), "Visit checked out.");
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiResponse<CheckInHeaderDto>.Fail(ex.Message));
        }
    }

    [HttpGet("incidents")]
    public async Task<ActionResult<ApiResponse<List<IncidentDto>>>> Incidents([FromQuery] string patientId, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(patientId))
        {
            return BadRequest(ApiResponse<List<IncidentDto>>.Fail("Patient is required."));
        }

        return Success(await _checkIns.ListIncidentsAsync(patientId, ct));
    }

    [HttpPost("incidents/{incidentKey}/discharge")]
    public async Task<ActionResult<ApiResponse<IncidentDto>>> Discharge(string incidentKey, CancellationToken ct)
    {
        try
        {
            return Success(await _checkIns.DischargeAsync(incidentKey, ct), "Incident discharged.");
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiResponse<IncidentDto>.Fail(ex.Message));
        }
    }

    [HttpPost("incidents/merge")]
    public async Task<ActionResult<ApiResponse<IncidentDto>>> Merge([FromBody] IncidentMergeRequest request, CancellationToken ct)
    {
        try
        {
            return Success(await _checkIns.MergeAsync(request, ct), "Incidents merged.");
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiResponse<IncidentDto>.Fail(ex.Message));
        }
    }
}
