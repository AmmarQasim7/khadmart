namespace KhadMart.API.Models
{
    public class FarmerUpdateDto
    {
        public string? Name { get; set; }
        public string? Mobile { get; set; }
        public string? Region { get; set; }
        public string? Role { get; set; }
        public bool? IsVerified { get; set; }
    }
}