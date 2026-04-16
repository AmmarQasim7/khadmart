using KhadMart.API.Data;
using KhadMart.API.Models;
using Microsoft.EntityFrameworkCore;

namespace KhadMart.API.Repositories
{
    public class PaymentRepository : IPaymentRepository
    {
        private readonly KhadMartDbContext _context;

        public PaymentRepository(KhadMartDbContext context)
        {
            _context = context;
        }

        // ✅ CRUD
        public void AddPayment(Payment payment)
        {
            payment.CreatedAt = DateTime.UtcNow;
            payment.UpdatedAt = DateTime.UtcNow;
            payment.Status = string.IsNullOrEmpty(payment.Status) ? "Pending" : payment.Status;

            _context.Payments.Add(payment);
        }

        public void UpdatePayment(Payment payment)
        {
            payment.UpdatedAt = DateTime.UtcNow;
            _context.Payments.Attach(payment);
            _context.Entry(payment).State = EntityState.Modified;
        }

        public void DeletePayment(int id)
        {
            var payment = _context.Payments.Find(id);
            if (payment != null)
            {
                _context.Payments.Remove(payment);
            }
        }

        // ✅ Persistence
        public void SaveChanges()
        {
            _context.SaveChanges();
        }

        // ✅ Retrieval
        public Payment? GetPaymentById(int id)
        {
            return _context.Payments
                .Include(p => p.Booking)
                .FirstOrDefault(p => p.Id == id);
        }

        public IEnumerable<Payment> GetPaymentsByBooking(int bookingId)
        {
            return _context.Payments
                .Include(p => p.Booking)
                .Where(p => p.BookingId == bookingId)
                .ToList();
        }

        public IEnumerable<Payment> GetAllPayments()
        {
            return _context.Payments
                .Include(p => p.Booking)
                .ToList();
        }

        public IEnumerable<Payment> GetPaymentsByStatus(string status)
        {
            return _context.Payments
                .Include(p => p.Booking)
                .Where(p => p.Status == status)
                .ToList();
        }

        // ✅ Async versions
        public async Task<Payment?> GetPaymentByIdAsync(int id)
        {
            return await _context.Payments
                .Include(p => p.Booking)
                .FirstOrDefaultAsync(p => p.Id == id);
        }

        public async Task<IEnumerable<Payment>> GetPaymentsByBookingAsync(int bookingId)
        {
            return await _context.Payments
                .Include(p => p.Booking)
                .Where(p => p.BookingId == bookingId)
                .ToListAsync();
        }

        public async Task<IEnumerable<Payment>> GetAllPaymentsAsync()
        {
            return await _context.Payments
                .Include(p => p.Booking)
                .ToListAsync();
        }

        public async Task<IEnumerable<Payment>> GetPaymentsByStatusAsync(string status)
        {
            return await _context.Payments
                .Include(p => p.Booking)
                .Where(p => p.Status == status)
                .ToListAsync();
        }
    }
}