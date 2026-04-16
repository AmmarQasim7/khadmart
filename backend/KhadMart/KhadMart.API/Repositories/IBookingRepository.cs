using KhadMart.API.Models;

namespace KhadMart.API.Repositories
{
    public interface IBookingRepository
    {
        // ✅ CRUD operations
        void AddBooking(Booking booking);
        void UpdateBooking(Booking booking);
        void DeleteBooking(int id);

        // ✅ Retrieval
        Booking? GetBookingById(int id);
        IEnumerable<Booking> GetBookingsByFarmer(int farmerId);
        IEnumerable<Booking> GetAllBookings();

        // ✅ Filters
        IEnumerable<Booking> GetBookingsByStatus(string status);

        // ✅ Persistence
        void SaveChanges();

        // ✅ Async versions (scalable for EF Core)
        Task<Booking?> GetBookingByIdAsync(int id);
        Task<IEnumerable<Booking>> GetBookingsByFarmerAsync(int farmerId);
        Task<IEnumerable<Booking>> GetAllBookingsAsync();
        Task<IEnumerable<Booking>> GetBookingsByStatusAsync(string status);
    }
}