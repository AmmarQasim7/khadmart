namespace KhadMart.API.DTOs
{
    public class RefreshTokenDto
    {
        public string CNIC { get; set; } = string.Empty;   // Farmer/Admin CNIC
        public string RefreshToken { get; set; } = string.Empty; // Current refresh token
    }
}