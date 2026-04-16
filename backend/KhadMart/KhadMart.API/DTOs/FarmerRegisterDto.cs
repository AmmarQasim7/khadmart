namespace KhadMart.API.DTOs
{
    public class FarmerRegisterDto
    {
        public string CNIC { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Mobile { get; set; } = string.Empty;
        public string Region { get; set; } = string.Empty;
        public string Password { get; set; }
    }
}