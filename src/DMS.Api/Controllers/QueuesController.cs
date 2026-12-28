using DMS.Application.Common.Models;
using DMS.Application.Features.Dental;
using Microsoft.AspNetCore.Mvc;

namespace DMS.Api.Controllers;

[Route("api/v1/queues")]
public class QueuesController : ApiControllerBase
{
    private readonly IQueueService _queues;

    public QueuesController(IQueueService queues)
    {
        _queues = queues;
    }

    [HttpGet("dashboard")]
    public async Task<ActionResult<ApiResponse<QueueDashboardDto>>> Dashboard(
        [FromQuery] string branchId,
        [FromQuery] string? date,
        [FromQuery] string? dentistId,
        [FromQuery] string? status,
        [FromQuery] string? priority,
        [FromQuery] string? visitType,
        CancellationToken ct)
    {
        try
        {
            var board = await _queues.GetDashboardAsync(branchId, date ?? string.Empty, dentistId, status, priority, visitType, ct);
            return Success(board);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiResponse<QueueDashboardDto>.Fail(ex.Message));
        }
    }

    [HttpPost("call-next")]
    public async Task<ActionResult<ApiResponse<QueueTicketDto>>> CallNext([FromQuery] string branchId, [FromQuery] string? date, CancellationToken ct)
    {
        try
        {
            var ticket = await _queues.CallNextAsync(branchId, date ?? string.Empty, GetOperatorName(), ct);
            return Success(ticket, $"{ticket.QueueNumber} called.");
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiResponse<QueueTicketDto>.Fail(ex.Message));
        }
    }

    [HttpPost("tickets/{id}/actions/{action}")]
    public async Task<ActionResult<ApiResponse<QueueTicketDto>>> Act(string id, string action, [FromBody] QueueActionRequest? request, CancellationToken ct)
    {
        try
        {
            var ticket = await _queues.ActAsync(id, action, request ?? new QueueActionRequest(), GetOperatorName(), ct);
            return Success(ticket);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ApiResponse<QueueTicketDto>.Fail(ex.Message));
        }
    }
}
