using DMS.Application.Common.Interfaces;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Logging;

namespace DMS.Infrastructure.Realtime;

public class SignalRNotifier : IRealtimeNotifier
{
    private readonly IHubContext<NotificationHub, INotificationClient> _hub;
    private readonly ILogger<SignalRNotifier> _logger;

    public SignalRNotifier(IHubContext<NotificationHub, INotificationClient> hub, ILogger<SignalRNotifier> logger)
    {
        _hub = hub;
        _logger = logger;
    }

    public async Task EntityChangedAsync(string entityName, string action, int entityId, object? payload, CancellationToken cancellationToken = default)
    {
        try
        {
            await _hub.Clients.All.EntityChanged(new { Entity = entityName, Action = action, EntityId = entityId, Data = payload, TimestampUtc = DateTime.UtcNow });
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to send EntityChanged realtime notification for {Entity}", entityName);
        }
    }

    public async Task NotifyUserAsync(int userId, string method, object payload, CancellationToken cancellationToken = default)
    {
        try
        {
            await _hub.Clients.All.Notify(new { UserId = userId, Method = method, Payload = payload });
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to send realtime notification to user {UserId}", userId);
        }
    }

    public async Task NotifyRoleAsync(string role, string method, object payload, CancellationToken cancellationToken = default)
    {
        try
        {
            await _hub.Clients.All.Notify(new { Role = role, Method = method, Payload = payload });
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to send realtime notification to role {Role}", role);
        }
    }

    public async Task BroadcastAsync(string method, object payload, CancellationToken cancellationToken = default)
    {
        try
        {
            await _hub.Clients.All.Notify(new { Method = method, Payload = payload });
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to broadcast realtime notification");
        }
    }
}
