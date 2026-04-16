using System.ComponentModel.DataAnnotations;

namespace KhadMart.API.Models
{
    public class Booking
    {
        public int Id { get; set; }

        // ✅ Farmer relation
        [Required]
        public int FarmerId { get; set; }              // FK to Farmer
        public Farmer Farmer { get; set; }             // Navigation property

        // ✅ Product relation
        [Required]
        public int ProductId { get; set; }             // FK to Product
        public Product Product { get; set; }           // Navigation property

        // ✅ Booking details
        [Range(1, int.MaxValue, ErrorMessage = "Quantity must be at least 1")]
        public int Quantity { get; set; }

        public DateTime BookingDate { get; set; } = DateTime.UtcNow;

        // ✅ Status (enum-like string)
        // Values: Pending, Approved, Rejected, Completed, Cancelled
        [Required, StringLength(20)]
        public string Status { get; set; } = "Pending";

        // ✅ Optional remarks
        [StringLength(500)]
        public string? Notes { get; set; }

        // ✅ Audit fields
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // ✅ Navigation property for Payments
        public ICollection<Payment>? Payments { get; set; }
    }
}