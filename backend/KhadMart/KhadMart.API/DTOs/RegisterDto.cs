namespace KhadMart.API.DTOs
{
    public class RegisterDto
    {
        public string CNIC { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Mobile { get; set; } = string.Empty;
        public string Region { get; set; } = string.Empty;

        // ✅ OTP optional (Farmer ke liye required check controller me hoga)
        public string? OTP { get; set; }

        public string Password { get; set; } = string.Empty;
    }
}