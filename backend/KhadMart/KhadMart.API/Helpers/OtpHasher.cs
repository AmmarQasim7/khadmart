using System.Security.Cryptography;
using System.Text;

namespace KhadMart.API.Helpers
{
    public static class OtpHasher
    {
        public static string HashOtp(string otp)
        {
            using (var sha256 = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(otp);
                var hash = sha256.ComputeHash(bytes);
                return Convert.ToBase64String(hash);
            }
        }

        // ✅ Verify OTP against stored hash
        public static bool VerifyOtp(string otp, string hashedOtp)
        {
            var newHash = HashOtp(otp);
            return newHash == hashedOtp;
        }
    }
}