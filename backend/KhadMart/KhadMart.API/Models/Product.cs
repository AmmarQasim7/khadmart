using System.ComponentModel.DataAnnotations;

namespace KhadMart.API.Models
{
    public class Product
    {
        public int Id { get; set; }

        // ✅ Product details
        [Required, StringLength(100)]
        public string Name { get; set; } = string.Empty;

        [Required]
        public ProductCategory Category { get; set; }

        [Range(typeof(decimal), "0", "79228162514264337593543950335")]
        public decimal Price { get; set; }

        [Range(0, int.MaxValue)]
        public int Stock { get; set; }

        [Range(0, 1)]
        public decimal SubsidyRate { get; set; } = 0.0m;

        // ✅ Optional fields
        [StringLength(50)]
        public string? Region { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        // ✅ Audit fields
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        // ✅ Navigation properties
        public ICollection<Booking>? Bookings { get; set; }
    }

    public enum ProductCategory
    {
        Fertilizer,
        Seeds,
        Sprays,
        Tools,
        Machinery
    }
}