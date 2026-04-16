using System.Security.Cryptography;

namespace KhadMart.API.Helpers
{
    public static class OTPGenerator
    {
        public static string GenerateOTP(int length = 6)
        {
            // ✅ Cryptographically secure OTP
            var bytes = new byte[length];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(bytes);
            }

            // Convert to numeric string
            var otp = string.Join("", bytes.Select(b => (b % 10).ToString()));
            return otp.Substring(0, length);
        }
    }
}