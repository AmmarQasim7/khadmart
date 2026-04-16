namespace KhadMart.API.Models
{
    public class BookingCreateDto
    {
        public int FarmerId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public string? Notes { get; set; }
    }
}