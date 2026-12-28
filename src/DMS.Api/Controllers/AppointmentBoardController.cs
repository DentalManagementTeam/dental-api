using DMS.Application.Common.Models;
using DMS.Application.Features.Dental;
using Microsoft.AspNetCore.Mvc;

namespace DMS.Api.Controllers;

[Route("api/v1/appointment-board")]
public class AppointmentBoardController : ApiControllerBase
{
    private readonly IAppointmentBoardService _board;

    public AppointmentBoardController(IAppointmentBoardService board)
    {
        _board = board;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<AppointmentBoardDto>>> Get([FromQuery] string branchId, [FromQuery] string date, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(branchId) || string.IsNullOrWhiteSpace(date))
        {
            return BadRequest(ApiResponse<AppointmentBoardDto>.Fail("Branch and date are required."));
        }

        return Success(await _board.GetBoardAsync(branchId, date, ct));
    }

    [HttpPost("appointments")]
    public async Task<ActionResult<ApiResponse<AppointmentDto>>> Book([FromBody] BookBoardAppointmentRequest request, CancellationToken ct)
    {
        try
        {
            var created = await _board.BookAsync(request, GetOperatorName(), ct);
            return CreatedResponse(created, "Appointment booked.");
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiResponse<AppointmentDto>.Fail(ex.Message));
        }
    }

    [HttpPost("appointments/{appointmentKey}/status")]
    public async Task<ActionResult<ApiResponse<AppointmentDto>>> Status(string appointmentKey, [FromBody] BoardStatusRequest request, CancellationToken ct)
    {
        try
        {
            return Success(await _board.ChangeStatusAsync(appointmentKey, request, GetOperatorName(), ct));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiResponse<AppointmentDto>.Fail(ex.Message));
        }
    }

    [HttpPost("appointments/{appointmentKey}/reschedule")]
    public async Task<ActionResult<ApiResponse<AppointmentDto>>> Reschedule(string appointmentKey, [FromBody] RescheduleBoardRequest request, CancellationToken ct)
    {
        try
        {
            return Success(await _board.RescheduleAsync(appointmentKey, request, GetOperatorName(), ct));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiResponse<AppointmentDto>.Fail(ex.Message));
        }
    }

    [HttpPost("appointments/{appointmentKey}/remind")]
    public async Task<ActionResult<ApiResponse<bool>>> Remind(string appointmentKey, CancellationToken ct)
    {
        try
        {
            return Success(await _board.RemindAsync(appointmentKey, GetOperatorName(), ct), "Reminder queued.");
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiResponse<bool>.Fail(ex.Message));
        }
    }

    [HttpGet("appointments/{appointmentKey}/history")]
    public async Task<ActionResult<ApiResponse<List<BoardHistoryDto>>>> History(string appointmentKey, CancellationToken ct) =>
        Success(await _board.HistoryAsync(appointmentKey, ct));

    [HttpGet("patients/{patientKey}/edges")]
    public async Task<ActionResult<ApiResponse<PatientVisitEdgeDto>>> Edges(string patientKey, [FromQuery] string date, CancellationToken ct) =>
        Success(await _board.PatientEdgesAsync(patientKey, date, ct));

    [HttpGet("reports")]
    public async Task<ActionResult<ApiResponse<List<BoardReportRowDto>>>> Report(
        [FromQuery] string branchId,
        [FromQuery] string date,
        [FromQuery] string kind,
        [FromQuery] string? dentistId,
        [FromQuery] string? patientId,
        CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(branchId) || string.IsNullOrWhiteSpace(date))
        {
            return BadRequest(ApiResponse<List<BoardReportRowDto>>.Fail("Branch and date are required."));
        }

        return Success(await _board.ReportAsync(branchId, date, kind, dentistId, patientId, ct));
    }

    [HttpGet("blocks")]
    public async Task<ActionResult<ApiResponse<List<BoardBlockDto>>>> Blocks([FromQuery] string branchId, [FromQuery] string from, [FromQuery] string to, [FromQuery] string? dentistId, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(branchId) || string.IsNullOrWhiteSpace(from) || string.IsNullOrWhiteSpace(to))
        {
            return BadRequest(ApiResponse<List<BoardBlockDto>>.Fail("Branch and date range are required."));
        }

        return Success(await _board.GetBlocksAsync(branchId, from, to, dentistId, ct));
    }

    [HttpPost("blocks")]
    public async Task<ActionResult<ApiResponse<BoardBlockDto>>> Block([FromBody] BoardBlockRequest request, CancellationToken ct)
    {
        try
        {
            return Success(await _board.BlockAsync(request, GetOperatorName(), ct), "Time blocked.");
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiResponse<BoardBlockDto>.Fail(ex.Message));
        }
    }

    [HttpPut("blocks/{blockKey}")]
    public async Task<ActionResult<ApiResponse<BoardBlockDto>>> UpdateBlock(string blockKey, [FromBody] BoardBlockRequest request, CancellationToken ct)
    {
        try
        {
            return Success(await _board.UpdateBlockAsync(blockKey, request, GetOperatorName(), ct), "Block updated.");
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiResponse<BoardBlockDto>.Fail(ex.Message));
        }
    }

    [HttpDelete("blocks/{blockKey}")]
    public async Task<ActionResult<ApiResponse<bool>>> RemoveBlock(string blockKey, CancellationToken ct)
    {
        try
        {
            return Success(await _board.RemoveBlockAsync(blockKey, GetOperatorName(), ct));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiResponse<bool>.Fail(ex.Message));
        }
    }

    [HttpGet("blocks/history")]
    public async Task<ActionResult<ApiResponse<List<BoardHistoryDto>>>> BlockHistory([FromQuery] string branchId, [FromQuery] string date, CancellationToken ct) =>
        Success(await _board.BlockHistoryAsync(branchId, date, ct));

    [HttpPut("settings")]
    public async Task<ActionResult<ApiResponse<AppointmentBoardDto>>> Settings([FromBody] BoardSettingsRequest request, CancellationToken ct)
    {
        try
        {
            return Success(await _board.SaveSettingsAsync(request, ct), "Board settings saved.");
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiResponse<AppointmentBoardDto>.Fail(ex.Message));
        }
    }

    [HttpPost("visit-types")]
    public async Task<ActionResult<ApiResponse<BoardVisitTypeDto>>> VisitType([FromBody] BoardCatalogRequest request, CancellationToken ct)
    {
        try
        {
            return Success(await _board.SaveVisitTypeAsync(request, ct));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiResponse<BoardVisitTypeDto>.Fail(ex.Message));
        }
    }

    [HttpPost("reasons")]
    public async Task<ActionResult<ApiResponse<BoardReasonDto>>> Reason([FromBody] BoardCatalogRequest request, CancellationToken ct)
    {
        try
        {
            return Success(await _board.SaveReasonAsync(request, ct));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiResponse<BoardReasonDto>.Fail(ex.Message));
        }
    }

    [HttpPost("resources")]
    public async Task<ActionResult<ApiResponse<BoardResourceDto>>> CreateResource([FromBody] BoardResourceWrite request, CancellationToken ct)
    {
        try
        {
            return Success(await _board.SaveResourceAsync(request, ct), "Resource saved.");
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiResponse<BoardResourceDto>.Fail(ex.Message));
        }
    }

    [HttpPut("resources/{resourceKey}")]
    public async Task<ActionResult<ApiResponse<BoardResourceDto>>> UpdateResource(string resourceKey, [FromBody] BoardResourceWrite request, CancellationToken ct)
    {
        try
        {
            request.Id = resourceKey;
            return Success(await _board.SaveResourceAsync(request, ct), "Resource saved.");
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiResponse<BoardResourceDto>.Fail(ex.Message));
        }
    }

    [HttpPut("resources/shifts")]
    public async Task<ActionResult<ApiResponse<List<BoardShiftDto>>>> Shifts([FromBody] BoardShiftRequest request, CancellationToken ct)
    {
        try
        {
            return Success(await _board.SaveShiftsAsync(request, ct));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiResponse<List<BoardShiftDto>>.Fail(ex.Message));
        }
    }

    [HttpPost("substitutions")]
    public async Task<ActionResult<ApiResponse<BoardSubstitutionDto>>> Substitute([FromBody] BoardSubstitutionRequest request, CancellationToken ct)
    {
        try
        {
            return Success(await _board.SubstituteAsync(request, ct));
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiResponse<BoardSubstitutionDto>.Fail(ex.Message));
        }
    }
}
