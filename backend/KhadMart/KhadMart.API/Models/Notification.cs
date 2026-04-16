using System.ComponentModel.DataAnnotations;

namespace KhadMart.API.Models
{
    public class Notification
    {
        public int Id { get; set; }

        // ✅ Farmer relation
        [Required]
        public int FarmerId { get; set; }              // FK to Farmer
        public Farmer Farmer { get; set; }             // Navigation property

        // ✅ Notification details
        [Required, StringLength(500)]
        public string Message { get; set; } = string.Empty;

        // Allowed values: SMS, Email, OTP, Push
        [Required, StringLength(20)]
        public string Type { get; set; } = "SMS";

        public DateTime SentAt { get; set; } = DateTime.UtcNow;

        // ✅ Status values: Sent, Failed, Delivered, Queued
        [Required, StringLength(20)]
        public string Status { get; set; } = "Sent";

        // ✅ Provider info (Twilio, SMTP, Local SMS Gateway, Firebase, etc.)
        [StringLength(50)]
        public string? Provider { get; set; } = "System";

        // ✅ Optional metadata
        [StringLength(100)]
        public string? ReferenceId { get; set; }       // e.g., provider transaction ID

        [StringLength(500)]
        public string? Notes { get; set; }             // optional remarks

        // ✅ Audit fields
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}