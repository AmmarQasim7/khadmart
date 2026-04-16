using KhadMart.API.Data;
using KhadMart.API.Models;
using Microsoft.EntityFrameworkCore;

namespace KhadMart.API.Repositories
{
    public class BookingRepository : IBookingRepository
    {
        private readonly KhadMartDbContext _context;

        public BookingRepository(KhadMartDbContext context)
        {
            _context = context;
        }

        // ✅ CRUD
        public void AddBooking(Booking booking)
        {
            booking.CreatedAt = DateTime.UtcNow;
            booking.UpdatedAt = DateTime.UtcNow;
            booking.Status = "Pending";
            _context.Bookings.Add(booking);
        }

        public void UpdateBooking(Booking booking)
        {
            booking.UpdatedAt = DateTime.UtcNow;
            _context.Bookings.Attach(booking);
            _context.Entry(booking).State = EntityState.Modified;
        }

        public void DeleteBooking(int id)
        {
            var booking = _context.Bookings.Find(id);
            if (booking != null)
            {
                _context.Bookings.Remove(booking);
            }
        }

        // ✅ Persistence
        public void SaveChanges()
        {
            _context.SaveChanges();
        }

        // ✅ Retrieval
        public Booking? GetBookingById(int id)
        {
            return _context.Bookings
                .Include(b => b.Product)
                .Include(b => b.Farmer)
                .FirstOrDefault(b => b.Id == id);
        }

        public IEnumerable<Booking> GetBookingsByFarmer(int farmerId)
        {
            return _context.Bookings
                .Include(b => b.Product)
                .Where(b => b.FarmerId == farmerId)
                .ToList();
        }

        public IEnumerable<Booking> GetAllBookings()
        {
            return _context.Bookings
                .Include(b => b.Product)
                .Include(b => b.Farmer)
                .ToList();
        }

        public IEnumerable<Booking> GetBookingsByStatus(string status)
        {
            return _context.Bookings
                .Include(b => b.Product)
                .Where(b => b.Status == status)
                .ToList();
        }

        // ✅ Async versions
        public async Task<Booking?> GetBookingByIdAsync(int id)
        {
            return await _context.Bookings
                .Include(b => b.Product)
                .Include(b => b.Farmer)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task<IEnumerable<Booking>> GetBookingsByFarmerAsync(int farmerId)
        {
            return await _context.Bookings
                .Include(b => b.Product)
                .Where(b => b.FarmerId == farmerId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Booking>> GetAllBookingsAsync()
        {
            return await _context.Bookings
                .Include(b => b.Product)
                .Include(b => b.Farmer)
                .ToListAsync();
        }

        public async Task<IEnumerable<Booking>> GetBookingsByStatusAsync(string status)
        {
            return await _context.Bookings
                .Include(b => b.Product)
                .Where(b => b.Status == status)
                .ToListAsync();
        }
    }
}