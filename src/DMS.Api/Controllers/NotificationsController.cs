using DMS.Application.Common.Models;
using DMS.Application.Features.Dental;
using Microsoft.AspNetCore.Mvc;

namespace DMS.Api.Controllers;

[ApiController]
[Route("api/v1/[controller]")]
public class NotificationsController : ApiControllerBase
{
    private readonly IDentalClinicService _service;

    public NotificationsController(IDentalClinicService service)
    {
        _service = service;
    }

    [HttpGet]
    public async Task<ActionResult<ApiResponse<List<NotificationMessageDto>>>> GetNotifications(
        [FromQuery] string? userId,
        [FromQuery] string? targetRole,
        [FromQuery] string? branchId,
        [FromQuery] string? channel,
        [FromQuery] string? eventName,
        [FromQuery] string? status,
        [FromQuery] bool? isRead,
        [FromQuery] string? search,
        [FromQuery] string? dateFrom,
        [FromQuery] string? dateTo,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken ct = default)
    {
        var filter = new NotificationFilterDto
        {
            UserId = userId,
            TargetRole = targetRole,
            BranchId = branchId,
            Channel = channel,
            Event = eventName,
            Status = status,
            IsRead = isRead,
            Search = search,
            DateFrom = dateFrom,
            DateTo = dateTo,
            Page = page,
            PageSize = pageSize
        };

        var items = await _service.GetNotificationsAsync(filter, ct);
        return Success(items);
    }

    [HttpGet("stats")]
    public async Task<ActionResult<ApiResponse<NotificationOverviewStatsDto>>> GetStats([FromQuery] string? branchId, CancellationToken ct = default)
    {
        var stats = await _service.GetNotificationOverviewStatsAsync(branchId, ct);
        return Success(stats);
    }

    [HttpGet("events")]
    public async Task<ActionResult<ApiResponse<List<NotificationEventDefinitionDto>>>> GetEventDefinitions(CancellationToken ct = default)
    {
        var events = await _service.GetNotificationEventDefinitionsAsync(ct);
        return Success(events);
    }

    [HttpGet("logs")]
    public async Task<ActionResult<ApiResponse<List<NotificationDeliveryLogDto>>>> GetDeliveryLogs(
        [FromQuery] string? notificationId,
        [FromQuery] string? channel,
        [FromQuery] string? status,
        CancellationToken ct = default)
    {
        var items = await _service.GetDeliveryLogsAsync(notificationId, channel, status, ct);
        return Success(items);
    }

    [HttpPost("logs/{id}/retry")]
    public async Task<ActionResult<ApiResponse<RetryDeliveryResultDto>>> RetryDeliveryLog(string id, CancellationToken ct = default)
    {
        var operatorName = GetOperatorName();
        var result = await _service.RetryDeliveryLogAsync(id, operatorName, ct);
        return Success(result);
    }

    [HttpGet("templates")]
    public async Task<ActionResult<ApiResponse<List<NotificationTemplateDto>>>> GetTemplates(
        [FromQuery] string? eventName,
        [FromQuery] string? channel,
        CancellationToken ct = default)
    {
        var items = await _service.GetNotificationTemplatesAsync(eventName, channel, ct);
        return Success(items);
    }

    [HttpPost("templates")]
    public async Task<ActionResult<ApiResponse<NotificationTemplateDto>>> CreateTemplate([FromBody] NotificationTemplateDto dto, CancellationToken ct = default)
    {
        var operatorName = GetOperatorName();
        var result = await _service.SaveNotificationTemplateAsync(dto, operatorName, ct);
        return Success(result);
    }

    [HttpPut("templates/{id}")]
    public async Task<ActionResult<ApiResponse<NotificationTemplateDto>>> UpdateTemplate(string id, [FromBody] NotificationTemplateDto dto, CancellationToken ct = default)
    {
        dto.Id = id;
        var operatorName = GetOperatorName();
        var result = await _service.SaveNotificationTemplateAsync(dto, operatorName, ct);
        return Success(result);
    }

    [HttpDelete("templates/{id}")]
    public async Task<ActionResult<ApiResponse<bool>>> DeleteTemplate(string id, CancellationToken ct = default)
    {
        var operatorName = GetOperatorName();
        var success = await _service.DeleteNotificationTemplateAsync(id, operatorName, ct);
        return Success(success);
    }

    [HttpGet("preferences")]
    public async Task<ActionResult<ApiResponse<UserNotificationPreferenceDto>>> GetPreferences(
        [FromQuery] string userId,
        [FromQuery] string? userType,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            return BadRequest(ApiResponse<UserNotificationPreferenceDto>.Fail("UserId is required."));
        }

        var result = await _service.GetUserNotificationPreferencesAsync(userId, userType, ct);
        return Success(result);
    }

    [HttpPut("preferences")]
    public async Task<ActionResult<ApiResponse<UserNotificationPreferenceDto>>> SavePreferences([FromBody] UserNotificationPreferenceDto dto, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(dto.UserId))
        {
            return BadRequest(ApiResponse<UserNotificationPreferenceDto>.Fail("UserId is required."));
        }

        var operatorName = GetOperatorName();
        var result = await _service.SaveUserNotificationPreferencesAsync(dto, operatorName, ct);
        return Success(result);
    }

    [HttpPost("dispatch")]
    public async Task<ActionResult<ApiResponse<NotificationMessageDto>>> DispatchNotification([FromBody] DispatchNotificationRequestDto request, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Event))
        {
            return BadRequest(ApiResponse<NotificationMessageDto>.Fail("Event name is required."));
        }

        var operatorName = GetOperatorName();
        var result = await _service.DispatchNotificationAsync(request, operatorName, ct);
        return Success(result);
    }

    [HttpPost("mark-all-read")]
    public async Task<ActionResult<ApiResponse<int>>> MarkAllNotificationsRead([FromBody] MarkAllReadRequest? request, CancellationToken ct = default)
    {
        var count = await _service.MarkAllNotificationsReadAsync(request?.UserId, request?.Role, request?.BranchId, ct);
        return Success(count);
    }

    [HttpPost("process-background")]
    public async Task<ActionResult<ApiResponse<int>>> ProcessPendingDeliveries(CancellationToken ct = default)
    {
        var count = await _service.ProcessPendingDeliveriesBackgroundAsync(ct);
        return Success(count);
    }

    [HttpPatch("{id}/read")]
    public async Task<ActionResult<ApiResponse<bool>>> MarkNotificationRead(string id, [FromBody] MarkReadRequest? request, CancellationToken ct = default)
    {
        var isRead = request?.IsRead ?? true;
        var success = await _service.MarkNotificationReadAsync(id, isRead, ct);
        if (!success)
        {
            return NotFound(ApiResponse<bool>.Fail($"Notification '{id}' was not found."));
        }
        return Success(true);
    }

    [HttpGet("item/{id}")]
    public async Task<ActionResult<ApiResponse<NotificationMessageDto>>> GetNotificationById(string id, CancellationToken ct = default)
    {
        var item = await _service.GetNotificationByIdAsync(id, ct);
        if (item == null)
        {
            return NotFound(ApiResponse<NotificationMessageDto>.Fail($"Notification '{id}' was not found."));
        }
        return Success(item);
    }
}

public class MarkReadRequest
{
    public bool IsRead { get; set; } = true;
}

public class MarkAllReadRequest
{
    public string? UserId { get; set; }
    public string? Role { get; set; }
    public string? BranchId { get; set; }
}
