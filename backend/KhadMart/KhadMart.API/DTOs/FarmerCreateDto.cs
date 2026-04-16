namespace KhadMart.API.Models
{
    public class FarmerCreateDto
    {
        public string CNIC { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Mobile { get; set; } = string.Empty;
        public string Region { get; set; } = string.Empty;
        public string? Role { get; set; } = "Farmer";
        public bool IsVerified { get; set; } = false;
    }
}