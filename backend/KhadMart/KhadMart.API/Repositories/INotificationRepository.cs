using KhadMart.API.Models;

namespace KhadMart.API.Repositories
{
    public interface INotificationRepository
    {
        // ✅ Sync CRUD operations
        void AddNotification(Notification notification);
        void UpdateNotification(Notification notification);
        void DeleteNotification(int id);

        // ✅ Sync Retrieval
        Notification? GetNotificationById(int id);
        IEnumerable<Notification> GetNotificationsByFarmer(int farmerId);
        IEnumerable<Notification> GetAllNotifications();
        IEnumerable<Notification> GetNotificationsByStatus(string status);

        // ✅ Sync Persistence
        void SaveChanges();

        // ✅ Async CRUD operations
        Task AddNotificationAsync(Notification notification);
        Task UpdateNotificationAsync(Notification notification); // optional if needed separately
        Task DeleteNotificationAsync(int id); // optional if needed separately

        // ✅ Async Retrieval
        Task<Notification?> GetNotificationByIdAsync(int id);
        Task<IEnumerable<Notification>> GetNotificationsByFarmerAsync(int farmerId);
        Task<IEnumerable<Notification>> GetAllNotificationsAsync();
        Task<IEnumerable<Notification>> GetNotificationsByStatusAsync(string status);

        // ✅ Async Persistence
        Task SaveChangesAsync();
    }
}