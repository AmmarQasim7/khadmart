namespace KhadMart.API.Models
{
    public class NotificationCreateDto
    {
        public int FarmerId { get; set; }
        public string Message { get; set; } = string.Empty;
        public string? Status { get; set; }
    }
}