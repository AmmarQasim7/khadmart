using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using KhadMart.API.Data;
using KhadMart.API.Models;
using Microsoft.EntityFrameworkCore;

namespace KhadMart.API.Controllers
{
    [Authorize(Roles = "Farmer")]
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentController : ControllerBase
    {
        private readonly KhadMartDbContext _context;

        public PaymentController(KhadMartDbContext context)
        {
            _context = context;
        }

        /// <summary>
        /// Records a payment for a specific booking.
        /// </summary>
        /// <param name="payment">Payment details including BookingId, Amount, and optional Notes.</param>
        /// <returns>
        /// 200 OK: Payment recorded successfully with paymentId.  
        /// 400 BadRequest: Invalid payment details.  
        /// 404 NotFound: Booking not found.  
        /// </returns>
        [HttpPost("make-payment")]
        public IActionResult MakePayment([FromBody] Payment payment)
        {
            if (payment == null || payment.Amount <= 0 || payment.BookingId <= 0)
                return BadRequest("Invalid payment details");

            var booking = _context.Bookings.Find(payment.BookingId);
            if (booking == null)
                return NotFound("Booking not found");

            payment.CreatedAt = DateTime.UtcNow;
            payment.UpdatedAt = DateTime.UtcNow;
            payment.Status = "Completed";

            _context.Payments.Add(payment);
            _context.SaveChanges();

            return Ok(new { message = "Payment recorded successfully", paymentId = payment.Id });
        }

        /// <summary>
        /// Retrieves all payments for a specific booking.
        /// </summary>
        /// <param name="bookingId">The booking ID to retrieve payments for.</param>
        /// <returns>
        /// 200 OK: List of payments for the booking.  
        /// 404 NotFound: Booking not found or no payments available.  
        /// </returns>
        [HttpGet("booking-payments/{bookingId}")]
        public IActionResult GetPayments(int bookingId)
        {
            var booking = _context.Bookings.Find(bookingId);
            if (booking == null)
                return NotFound("Booking not found");

            var payments = _context.Payments
                .Where(p => p.BookingId == bookingId)
                .ToList();

            if (!payments.Any())
                return NotFound("No payments found for this booking");

            return Ok(payments);
        }

        /// <summary>
        /// Retrieves a single payment by ID.
        /// </summary>
        /// <param name="id">The payment ID to retrieve.</param>
        /// <returns>
        /// 200 OK: Payment details including linked booking.  
        /// 404 NotFound: Payment not found.  
        /// </returns>
        [HttpGet("{id}")]
        public IActionResult GetPaymentById(int id)
        {
            var payment = _context.Payments
                .Include(p => p.Booking)
                .FirstOrDefault(p => p.Id == id);

            if (payment == null)
                return NotFound("Payment not found");

            return Ok(payment);
        }

        /// <summary>
        /// Updates an existing payment (status or notes).
        /// </summary>
        /// <param name="id">The payment ID to update.</param>
        /// <param name="updatedPayment">Updated payment details including Status and Notes.</param>
        /// <returns>
        /// 200 OK: Payment updated successfully.  
        /// 404 NotFound: Payment not found.  
        /// </returns>
        [HttpPut("update/{id}")]
        public IActionResult UpdatePayment(int id, [FromBody] Payment updatedPayment)
        {
            var payment = _context.Payments.Find(id);
            if (payment == null)
                return NotFound("Payment not found");

            payment.Status = updatedPayment.Status ?? payment.Status;
            payment.Notes = updatedPayment.Notes ?? payment.Notes;
            payment.UpdatedAt = DateTime.UtcNow;

            _context.Payments.Update(payment);
            _context.SaveChanges();

            return Ok(new { message = "Payment updated successfully", payment });
        }

        /// <summary>
        /// Deletes a payment if it is not completed.
        /// </summary>
        /// <param name="id">The payment ID to delete.</param>
        /// <returns>
        /// 200 OK: Payment deleted successfully.  
        /// 400 BadRequest: Completed payments cannot be deleted.  
        /// 404 NotFound: Payment not found.  
        /// </returns>
        [HttpDelete("delete/{id}")]
        public IActionResult DeletePayment(int id)
        {
            var payment = _context.Payments.Find(id);
            if (payment == null)
                return NotFound("Payment not found");

            if (payment.Status == "Completed")
                return BadRequest("Completed payments cannot be deleted");

            _context.Payments.Remove(payment);
            _context.SaveChanges();

            return Ok(new { message = "Payment deleted successfully" });
        }
    }
}