using Microsoft.AspNetCore.SignalR;

namespace Declaration.Web.Hubs
{
    public class NotificationHub : Hub
    {
        public override async Task OnConnectedAsync()
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, "TV");
            await base.OnConnectedAsync();
        }
    }
}
