namespace KhadMart.API.Models
{
    public class ProductUpdateDto
    {
        public string? Name { get; set; }
        public string? Category { get; set; }
        public string? Region { get; set; }
        public decimal? Price { get; set; }
        public int? Stock { get; set; }
        public decimal? SubsidyRate { get; set; }
    }
}