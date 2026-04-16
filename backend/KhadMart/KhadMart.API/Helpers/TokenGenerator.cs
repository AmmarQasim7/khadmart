using System.Security.Cryptography;

namespace KhadMart.API.Helpers
{
    public static class TokenGenerator
    {
        // ✅ Generate secure refresh token
        public static string GenerateRefreshToken()
        {
            return Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
        }

        // ✅ Generate secure random string (for OTP, email verification, etc.)
        public static string GenerateSecureToken(int length = 32)
        {
            var bytes = RandomNumberGenerator.GetBytes(length);
            return Convert.ToBase64String(bytes);
        }

        // ✅ Generate refresh token with expiry
        public static (string token, DateTime expiry) GenerateRefreshTokenWithExpiry(int days = 7)
        {
            string token = GenerateRefreshToken();
            DateTime expiry = DateTime.UtcNow.AddDays(days);
            return (token, expiry);
        }
    }
}