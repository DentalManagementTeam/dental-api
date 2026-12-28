using Microsoft.AspNetCore.SignalR;

namespace DMS.Infrastructure.Realtime;

public interface INotificationClient
{
    Task EntityChanged(object payload);
    Task Notify(object payload);
}

public class NotificationHub : Hub<INotificationClient>
{
    public const string HubRoute = "/hubs/notifications";
}
