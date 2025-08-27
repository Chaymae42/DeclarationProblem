using Declaration.Domain.Events;

namespace Declaration.Application.Interfaces
{
    

    // Diffuse aux écrans TV (SignalR) - implémentation côté Web
    public interface INotificationBroadcaster
    {
        Task BroadcastNewAsync(object tvPayload);
        Task BroadcastResolvedAsync(object tvPayload);
    }
}
