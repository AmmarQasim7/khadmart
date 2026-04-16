namespace KhadMart.API.DTOs
{
    public class LoginDto
    {
        // ✅ CNIC required for login
        public string CNIC { get; set; } = string.Empty;

        // ✅ Password required for login
        public string Password { get; set; } = string.Empty;

        // ✅ Optional role (Farmer/Admin) for clarity in multi-role systems
        public string? Role { get; set; }
    }
}