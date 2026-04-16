using System.ComponentModel.DataAnnotations;

namespace KhadMart.API.Models
{
    public class Payment
    {
        public int Id { get; set; }

        // ✅ Booking relation
        [Required]
        public int BookingId { get; set; }              // FK to Booking
        public Booking Booking { get; set; }            // Navigation property

        // ✅ Payment details
        [Range(1, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
        public decimal Amount { get; set; }

        // Allowed values: Cash, Easypaisa, JazzCash, Bank
        [Required, StringLength(20)]
        public string Method { get; set; } = "Cash";

        // Allowed values: Pending, Paid, Failed, Refunded
        [Required, StringLength(20)]
        public string Status { get; set; } = "Pending";

        public DateTime PaymentDate { get; set; } = DateTime.UtcNow;

        // ✅ Optional fields
        [StringLength(100)]
        public string? TransactionId { get; set; }       // Reference for Easypaisa/JazzCash/Bank

        [StringLength(500)]
        public string? Notes { get; set; }               // Optional remarks

        // ✅ Audit fields
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}