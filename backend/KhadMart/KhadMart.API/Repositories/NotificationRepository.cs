using KhadMart.API.Data;
using KhadMart.API.Models;
using Microsoft.EntityFrameworkCore;

namespace KhadMart.API.Repositories
{
    public class NotificationRepository : INotificationRepository
    {
        private readonly KhadMartDbContext _context;

        public NotificationRepository(KhadMartDbContext context)
        {
            _context = context;
        }

        // ✅ Sync Add
        public void AddNotification(Notification notification)
        {
            notification.CreatedAt = DateTime.UtcNow;
            notification.UpdatedAt = DateTime.UtcNow;
            notification.Status = string.IsNullOrEmpty(notification.Status) ? "Unread" : notification.Status;

            _context.Notifications.Add(notification);
        }

        // ✅ Async Add
        public async Task AddNotificationAsync(Notification notification)
        {
            notification.CreatedAt = DateTime.UtcNow;
            notification.UpdatedAt = DateTime.UtcNow;
            notification.Status = string.IsNullOrEmpty(notification.Status) ? "Unread" : notification.Status;

            await _context.Notifications.AddAsync(notification);
        }

        // ✅ Sync Get by Id
        public Notification? GetNotificationById(int id)
        {
            return _context.Notifications.FirstOrDefault(n => n.Id == id);
        }

        // ✅ Async Get by Id
        public async Task<Notification?> GetNotificationByIdAsync(int id)
        {
            return await _context.Notifications.FirstOrDefaultAsync(n => n.Id == id);
        }

        // ✅ Sync Get by Farmer
        public IEnumerable<Notification> GetNotificationsByFarmer(int farmerId)
        {
            return _context.Notifications
                           .Where(n => n.FarmerId == farmerId)
                           .OrderByDescending(n => n.SentAt)
                           .ToList();
        }

        // ✅ Async Get by Farmer
        public async Task<IEnumerable<Notification>> GetNotificationsByFarmerAsync(int farmerId)
        {
            return await _context.Notifications
                                 .Where(n => n.FarmerId == farmerId)
                                 .OrderByDescending(n => n.SentAt)
                                 .ToListAsync();
        }

        // ✅ Sync Get All
        public IEnumerable<Notification> GetAllNotifications()
        {
            return _context.Notifications
                           .OrderByDescending(n => n.SentAt)
                           .ToList();
        }

        // ✅ Async Get All
        public async Task<IEnumerable<Notification>> GetAllNotificationsAsync()
        {
            return await _context.Notifications
                                 .OrderByDescending(n => n.SentAt)
                                 .ToListAsync();
        }

        // ✅ Sync Filter by Status
        public IEnumerable<Notification> GetNotificationsByStatus(string status)
        {
            return _context.Notifications
                           .Where(n => n.Status == status)
                           .OrderByDescending(n => n.SentAt)
                           .ToList();
        }

        // ✅ Async Filter by Status
        public async Task<IEnumerable<Notification>> GetNotificationsByStatusAsync(string status)
        {
            return await _context.Notifications
                                 .Where(n => n.Status == status)
                                 .OrderByDescending(n => n.SentAt)
                                 .ToListAsync();
        }

        // ✅ Sync Update
        public void UpdateNotification(Notification notification)
        {
            notification.UpdatedAt = DateTime.UtcNow;
            _context.Notifications.Update(notification);
        }

        // ✅ Async Update (optional)
        public async Task UpdateNotificationAsync(Notification notification)
        {
            notification.UpdatedAt = DateTime.UtcNow;
            _context.Notifications.Update(notification);
            await Task.CompletedTask;
        }

        // ✅ Sync Delete
        public void DeleteNotification(int id)
        {
            var notification = _context.Notifications.Find(id);
            if (notification != null)
            {
                _context.Notifications.Remove(notification);
            }
        }

        // ✅ Async Delete (optional)
        public async Task DeleteNotificationAsync(int id)
        {
            var notification = await _context.Notifications.FindAsync(id);
            if (notification != null)
            {
                _context.Notifications.Remove(notification);
            }
        }

        // ✅ Sync Save
        public void SaveChanges()
        {
            _context.SaveChanges();
        }

        // ✅ Async Save
        public async Task SaveChangesAsync()
        {
            await _context.SaveChangesAsync();
        }
    }
}