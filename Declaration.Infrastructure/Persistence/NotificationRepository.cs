using Declaration.Application.Interfaces;
using Declaration.Domain.Entities;
using Declaration.Domain.Enums;
using Microsoft.EntityFrameworkCore;

using System;

namespace Declaration.Infrastructure.Persistence
{
    public class NotificationRepository : INotificationRepository
    {
        private readonly ApplicationDbContext _db; // remplace par ton DbContext
        public NotificationRepository(ApplicationDbContext db) => _db = db;

        public async Task<int> CreateAsync(Notification n)
        {
            _db.Notifications.Add(n);
            await _db.SaveChangesAsync();
            return n.Id;
        }

        public Task<List<Notification>> GetActiveNotificationsAsync()
            => _db.Notifications
                  .Where(n => n.Status == NotificationStatus.Pending || n.Status == NotificationStatus.Sent)
                  .OrderByDescending(n => n.CreatedAt)
                  .ToListAsync();

        public Task<Notification?> GetByIdAsync(int id)
            => _db.Notifications.FirstOrDefaultAsync(n => n.Id == id);

        public async Task<bool> UpdateAsync(Notification n)
        {
            _db.Notifications.Update(n);
            return await _db.SaveChangesAsync() > 0;
        }

        public async Task<bool> MarkAsReadAsync(int id)
        {
            var n = await _db.Notifications.FirstOrDefaultAsync(x => x.Id == id);
            if (n == null) return false;
            n.Status = NotificationStatus.Read;
            return await _db.SaveChangesAsync() > 0;
        }
    }
}
