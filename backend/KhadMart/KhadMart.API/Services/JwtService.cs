using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace KhadMart.API.Services
{
    public class JwtService
    {
        private readonly string _key;
        private readonly string _issuer;
        private readonly string _audience;
        private readonly int _expiryMinutes;

        public JwtService(IConfiguration config)
        {
            _key = config["JwtConfig:Key"] ?? throw new ArgumentNullException("JWT Key missing");
            _issuer = config["JwtConfig:Issuer"] ?? "KhadMartAPI";
            _audience = config["JwtConfig:Audience"] ?? "KhadMartUsers";
            _expiryMinutes = int.TryParse(config["JwtConfig:ExpiryMinutes"], out var minutes) ? minutes : 60;
        }

        // ✅ Generate JWT token with claims
        public string GenerateToken(string cnic, string role, string? name = null, string? mobile = null, string? region = null)
        {
            var claims = new List<Claim>
            {
                // CNIC as subject (unique identifier)
                new Claim(JwtRegisteredClaimNames.Sub, cnic),

                // Backup CNIC claim for easier extraction
                new Claim(ClaimTypes.NameIdentifier, cnic),

                // Role claim for role-based authorization
                new Claim(ClaimTypes.Role, role),

                // Custom role claim (optional, useful for debugging)
                new Claim("role", role),

                // Token metadata
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.Iat, DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString())
            };

            // ✅ Optional user details
            if (!string.IsNullOrEmpty(name))
                claims.Add(new Claim("name", name));
            if (!string.IsNullOrEmpty(mobile))
                claims.Add(new Claim("mobile", mobile));
            if (!string.IsNullOrEmpty(region))
                claims.Add(new Claim("region", region));

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_key));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: _issuer,
                audience: _audience,
                claims: claims,
                notBefore: DateTime.UtcNow,
                expires: DateTime.UtcNow.AddMinutes(_expiryMinutes),
                signingCredentials: creds
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        // ✅ Generate Refresh Token (random string)
        public string GenerateRefreshToken()
        {
            var randomBytes = new byte[64];
            using var rng = System.Security.Cryptography.RandomNumberGenerator.Create();
            rng.GetBytes(randomBytes);
            return Convert.ToBase64String(randomBytes);
        }

        // ✅ Validate Token (optional helper)
        public ClaimsPrincipal? ValidateToken(string token)
        {
            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(_key);

            try
            {
                var principal = tokenHandler.ValidateToken(token, new TokenValidationParameters
                {
                    ValidateIssuer = true,
                    ValidateAudience = true,
                    ValidateLifetime = true,
                    ValidateIssuerSigningKey = true,
                    ValidIssuer = _issuer,
                    ValidAudience = _audience,
                    IssuerSigningKey = new SymmetricSecurityKey(key),
                    ClockSkew = TimeSpan.Zero // ✅ no extra leeway
                }, out _);

                return principal;
            }
            catch
            {
                return null;
            }
        }
    }
}