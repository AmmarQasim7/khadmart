using KhadMart.API.Models;

namespace KhadMart.API.Repositories
{
    public interface IPaymentRepository
    {
        // ✅ CRUD operations
        void AddPayment(Payment payment);
        void UpdatePayment(Payment payment);
        void DeletePayment(int id);

        // ✅ Retrieval
        Payment? GetPaymentById(int id);
        IEnumerable<Payment> GetPaymentsByBooking(int bookingId);
        IEnumerable<Payment> GetAllPayments();

        // ✅ Filters
        IEnumerable<Payment> GetPaymentsByStatus(string status);

        // ✅ Persistence
        void SaveChanges();

        // ✅ Async versions (scalable for EF Core)
        Task<Payment?> GetPaymentByIdAsync(int id);
        Task<IEnumerable<Payment>> GetPaymentsByBookingAsync(int bookingId);
        Task<IEnumerable<Payment>> GetAllPaymentsAsync();
        Task<IEnumerable<Payment>> GetPaymentsByStatusAsync(string status);
    }
}