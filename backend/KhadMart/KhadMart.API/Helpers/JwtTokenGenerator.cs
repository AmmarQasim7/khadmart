using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.Text;

namespace KhadMart.API.Helpers
{
    public static class JwtTokenGenerator
    {
        public static string GenerateToken(
            string farmerId,
            string role,
            string key,
            string issuer,
            string audience,
            int expiryMinutes,
            string? name = null,
            string? mobile = null,
            string? region = null)
        {
            var claims = new List<Claim>
            {
                new Claim(JwtRegisteredClaimNames.Sub, farmerId),
                new Claim(ClaimTypes.Role, role),
                new Claim("role", role),
                new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                new Claim(JwtRegisteredClaimNames.Iat, DateTimeOffset.UtcNow.ToUnixTimeSeconds().ToString())
            };

            if (!string.IsNullOrEmpty(name))
                claims.Add(new Claim("name", name));
            if (!string.IsNullOrEmpty(mobile))
                claims.Add(new Claim("mobile", mobile));
            if (!string.IsNullOrEmpty(region))
                claims.Add(new Claim("region", region));

            // ✅ Ensure key length is valid
            if (string.IsNullOrEmpty(key) || key.Length < 32)
                throw new ArgumentException("JWT key must be at least 32 characters long.", nameof(key));

            var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
            var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
                issuer: issuer,
                audience: audience,
                claims: claims,
                notBefore: DateTime.UtcNow,
                expires: DateTime.UtcNow.AddMinutes(expiryMinutes),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }
    }
}