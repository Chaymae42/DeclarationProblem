using Declaration.Application.DTOs;
using Declaration.Application.Common;

namespace Declaration.Application.Interfaces
{
    public interface INotificationService
    {
        Task<ServiceResult<bool>> CreateNotificationAsync(CreateNotificationDto dto);
        Task<ServiceResult<List<NotificationDto>>> GetActiveNotificationsAsync();
        Task<ServiceResult<bool>> ResolveNotificationAsync(int notificationId, string resolvedBy);
        Task<ServiceResult<bool>> MarkAsReadAsync(int notificationId);
    }
}
