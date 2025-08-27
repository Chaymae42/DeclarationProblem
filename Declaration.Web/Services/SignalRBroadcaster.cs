using Declaration.Application.Interfaces;
using Declaration.Web.Hubs;
using Microsoft.AspNetCore.SignalR;

namespace Declaration.Web.Services
{
    public class SignalRBroadcaster : INotificationBroadcaster
    {
        private readonly IHubContext<NotificationHub> _hub;
        public SignalRBroadcaster(IHubContext<NotificationHub> hub) => _hub = hub;

        public Task BroadcastNewAsync(object tvPayload)
            => _hub.Clients.Group("TV").SendAsync("NewNotification", tvPayload);

        public Task BroadcastResolvedAsync(object tvPayload)
            => _hub.Clients.Group("TV").SendAsync("NotificationResolved", tvPayload);
    }
}
