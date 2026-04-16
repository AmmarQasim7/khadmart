using System.Security.Cryptography;
using System.Text;

namespace KhadMart.API.Helpers
{
    public static class PasswordHasher
    {
        // ✅ Hash password with PBKDF2 (salt + iterations)
        public static string HashPassword(string password)
        {
            // Generate random salt
            byte[] salt = new byte[16];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            // Derive key using PBKDF2
            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 100000, HashAlgorithmName.SHA256))
            {
                byte[] hash = pbkdf2.GetBytes(32);

                // Store salt + hash together (Base64)
                byte[] hashBytes = new byte[48];
                Buffer.BlockCopy(salt, 0, hashBytes, 0, 16);
                Buffer.BlockCopy(hash, 0, hashBytes, 16, 32);

                return Convert.ToBase64String(hashBytes);
            }
        }

        // ✅ Verify password against stored hash
        public static bool VerifyPassword(string password, string storedHash)
        {
            byte[] hashBytes = Convert.FromBase64String(storedHash);

            // Extract salt
            byte[] salt = new byte[16];
            Buffer.BlockCopy(hashBytes, 0, salt, 0, 16);

            // Extract stored hash
            byte[] storedSubHash = new byte[32];
            Buffer.BlockCopy(hashBytes, 16, storedSubHash, 0, 32);

            // Derive key again
            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, 100000, HashAlgorithmName.SHA256))
            {
                byte[] newHash = pbkdf2.GetBytes(32);

                // Compare byte arrays
                return newHash.SequenceEqual(storedSubHash);
            }
        }
    }
}