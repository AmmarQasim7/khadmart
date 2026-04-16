using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KhadMart.API.Models
{
    public class Farmer
    {
        public int Id { get; set; }

        // ✅ Identity fields
        [Required, StringLength(15)]
        public string CNIC { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required, StringLength(15)]
        public string Mobile { get; set; } = string.Empty;

        [Required, StringLength(50)]
        public string Region { get; set; } = string.Empty;

        // ✅ Verification
        public bool IsVerified { get; set; } = false;
        public string? OTP { get; set; }
        public DateTime? OtpExpiry { get; set; }
        public DateTime? LastOtpSent { get; set; }

        // ✅ Security
        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        [Required, StringLength(20)]
        public string Role { get; set; } = "Farmer";   // Default role = Farmer, can be Admin

        public string RefreshToken { get; set; } = string.Empty;
        public DateTime? RefreshTokenExpiry { get; set; }

        // ✅ Audit fields
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // ✅ Navigation properties (relationships)
        public ICollection<Booking>? Bookings { get; set; }
        public ICollection<Notification>? Notifications { get; set; }
    }
}