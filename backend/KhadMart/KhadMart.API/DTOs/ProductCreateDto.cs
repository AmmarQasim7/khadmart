namespace KhadMart.API.Models
{
    public class ProductCreateDto
    {
        public string Name { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string? Region { get; set; }
        public decimal Price { get; set; }
        public int Stock { get; set; }
        public decimal? SubsidyRate { get; set; }
    }
}