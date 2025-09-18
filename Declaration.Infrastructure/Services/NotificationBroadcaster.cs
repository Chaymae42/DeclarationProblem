using Declaration.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace Declaration.Infrastructure.Services
{
    public class NotificationBroadcaster : INotificationBroadcaster
    {
        private readonly ILogger<NotificationBroadcaster> _logger;

        public NotificationBroadcaster(ILogger<NotificationBroadcaster> logger)
        {
            _logger = logger;
        }

        public Task BroadcastNewAsync(object tvPayload)
        {
            _logger.LogInformation("📺 BROADCASTER: Diffusion d'une nouvelle notification - Payload: {Payload}", tvPayload);
            // Ici vous pourriez ajouter d'autres mécanismes de diffusion (WebSocket, etc.)
            return Task.CompletedTask;
        }

        public Task BroadcastResolvedAsync(object tvPayload)
        {
            _logger.LogInformation("✅ BROADCASTER: Diffusion de résolution de notification - Payload: {Payload}", tvPayload);
            // Ici vous pourriez ajouter d'autres mécanismes de diffusion (WebSocket, etc.)
            return Task.CompletedTask;
        }
    }
}
