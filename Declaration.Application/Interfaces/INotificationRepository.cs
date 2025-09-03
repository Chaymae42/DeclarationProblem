using Declaration.Domain.Entities;

namespace Declaration.Application.Interfaces
{
    public interface INotificationRepository
    {
        Task<int> CreateAsync(Notification n);
        Task<List<Notification>> GetActiveNotificationsAsync();
        Task<Notification?> GetByIdAsync(int id);
        Task<bool> UpdateAsync(Notification n);
        Task<bool> MarkAsReadAsync(int id);
    }
}
