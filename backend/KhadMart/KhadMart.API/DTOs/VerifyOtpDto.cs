namespace KhadMart.API.DTOs
{
    public class VerifyOtpDto
    {
        // ✅ CNIC required for identifying Farmer/Admin
        public string CNIC { get; set; } = string.Empty;

        // ✅ OTP required for verification
        public string OTP { get; set; } = string.Empty;

        // ✅ Optional role (Farmer/Admin) for clarity in multi-role verification
        public string? Role { get; set; }
    }
}