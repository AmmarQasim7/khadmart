using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using KhadMart.API.DTOs;
using KhadMart.API.Models;
using KhadMart.API.Repositories;
using KhadMart.API.Services;
using Microsoft.AspNetCore.Identity;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace KhadMart.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IFarmerRepository _farmerRepo;
        private readonly IOtpService _otpService;
        private readonly JwtService _jwtService;

        public AuthController(IFarmerRepository farmerRepo, IOtpService otpService, JwtService jwtService)
        {
            _farmerRepo = farmerRepo;
            _otpService = otpService;
            _jwtService = jwtService;
        }

        // ✅ Farmer registration (OTP required)
        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterDto dto)
        {
            if (string.IsNullOrEmpty(dto.OTP))
                return BadRequest("OTP is required for Farmer registration");

            if (_farmerRepo.ExistsByCNIC(dto.CNIC))
                return BadRequest("Farmer already registered");

            var passwordHasher = new PasswordHasher<Farmer>();
            var farmer = new Farmer
            {
                CNIC = dto.CNIC,
                Name = dto.Name,
                Mobile = dto.Mobile,
                Region = dto.Region,
                IsVerified = false,
                OTP = dto.OTP,
                PasswordHash = passwordHasher.HashPassword(null!, dto.Password),
                Role = "Farmer",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                LastOtpSent = DateTime.UtcNow,
                OtpExpiry = DateTime.UtcNow.AddMinutes(5)
            };

            _farmerRepo.AddFarmer(farmer);
            _farmerRepo.SaveChanges();

            return Ok(new { message = "Farmer registration successful" });
        }

        // ✅ Admin registration (OTP optional)
        [HttpPost("register-admin")]
        public IActionResult RegisterAdmin([FromBody] RegisterDto dto)
        {
            if (_farmerRepo.ExistsByCNIC(dto.CNIC))
                return BadRequest("Admin already registered");

            var passwordHasher = new PasswordHasher<Farmer>();
            var admin = new Farmer
            {
                CNIC = dto.CNIC,
                Name = dto.Name,
                Mobile = dto.Mobile,
                Region = dto.Region,
                IsVerified = string.IsNullOrEmpty(dto.OTP), // ✅ OTP optional
                OTP = dto.OTP,
                PasswordHash = passwordHasher.HashPassword(null!, dto.Password),
                Role = "Admin",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _farmerRepo.AddFarmer(admin);
            _farmerRepo.SaveChanges();

            return Ok(new { message = "Admin registration successful" });
        }

        // ✅ Farmer OTP verification
        [HttpPost("verify")]
        public IActionResult VerifyOtp([FromBody] VerifyOtpDto dto)
        {
            var farmer = _farmerRepo.GetFarmerByCNIC(dto.CNIC);
            if (farmer == null) return NotFound("Farmer not found");

            if (!_otpService.VerifyOtp(farmer, dto.OTP))
                return BadRequest("Invalid or expired OTP");

            farmer.IsVerified = true;
            farmer.UpdatedAt = DateTime.UtcNow;
            _farmerRepo.UpdateFarmer(farmer);
            _farmerRepo.SaveChanges();

            var token = _jwtService.GenerateToken(dto.CNIC, farmer.Role, farmer.Name, farmer.Mobile, farmer.Region);
            var refreshToken = _jwtService.GenerateRefreshToken();

            farmer.RefreshToken = refreshToken;
            farmer.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);
            _farmerRepo.UpdateFarmer(farmer);
            _farmerRepo.SaveChanges();

            return Ok(new { message = "Farmer verified", token, refreshToken });
        }

        // ✅ Admin OTP verification (only if OTP was provided)
        [HttpPost("verify-admin")]
        public IActionResult VerifyAdminOtp([FromBody] VerifyOtpDto dto)
        {
            var admin = _farmerRepo.GetFarmerByCNIC(dto.CNIC);
            if (admin == null || admin.Role != "Admin")
                return NotFound("Admin not found");

            if (string.IsNullOrEmpty(admin.OTP))
                return BadRequest("Admin did not register with OTP");

            if (!_otpService.VerifyOtp(admin, dto.OTP))
                return BadRequest("Invalid or expired OTP");

            admin.IsVerified = true;
            admin.UpdatedAt = DateTime.UtcNow;
            _farmerRepo.UpdateFarmer(admin);
            _farmerRepo.SaveChanges();

            var token = _jwtService.GenerateToken(dto.CNIC, admin.Role, admin.Name, admin.Mobile, admin.Region);
            var refreshToken = _jwtService.GenerateRefreshToken();

            admin.RefreshToken = refreshToken;
            admin.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);
            _farmerRepo.UpdateFarmer(admin);
            _farmerRepo.SaveChanges();

            return Ok(new { message = "Admin verified", token, refreshToken });
        }

        // ✅ Farmer login
        [HttpPost("login")]
        public IActionResult Login([FromBody] LoginDto dto)
        {
            var farmer = _farmerRepo.GetFarmerByCNIC(dto.CNIC);
            if (farmer == null || farmer.Role != "Farmer")
                return NotFound("Farmer not found");

            var passwordHasher = new PasswordHasher<Farmer>();
            var result = passwordHasher.VerifyHashedPassword(farmer, farmer.PasswordHash, dto.Password);

            if (result == PasswordVerificationResult.Failed)
                return BadRequest("Invalid credentials");

            var token = _jwtService.GenerateToken(dto.CNIC, farmer.Role, farmer.Name, farmer.Mobile, farmer.Region);
            var refreshToken = _jwtService.GenerateRefreshToken();

            farmer.RefreshToken = refreshToken;
            farmer.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);
            _farmerRepo.UpdateFarmer(farmer);
            _farmerRepo.SaveChanges();

            return Ok(new { message = "Farmer login successful", token, refreshToken });
        }

        // ✅ Admin login
        [HttpPost("login-admin")]
        public IActionResult LoginAdmin([FromBody] LoginDto dto)
        {
            var admin = _farmerRepo.GetFarmerByCNIC(dto.CNIC);
            if (admin == null || admin.Role != "Admin")
                return NotFound("Admin not found");

            var passwordHasher = new PasswordHasher<Farmer>();
            var result = passwordHasher.VerifyHashedPassword(admin, admin.PasswordHash, dto.Password);

            if (result == PasswordVerificationResult.Failed)
                return BadRequest("Invalid credentials");

            if (!admin.IsVerified)
                return BadRequest("Admin must verify OTP before login");

            var token = _jwtService.GenerateToken(dto.CNIC, admin.Role, admin.Name, admin.Mobile, admin.Region);
            var refreshToken = _jwtService.GenerateRefreshToken();

            admin.RefreshToken = refreshToken;
            admin.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);
            _farmerRepo.UpdateFarmer(admin);
            _farmerRepo.SaveChanges();

            return Ok(new { message = "Admin login successful", token, refreshToken });
        }

        // ✅ Refresh token
        [HttpPost("refresh-token")]
        public IActionResult RefreshToken([FromBody] RefreshTokenDto dto)
        {
            var user = _farmerRepo.GetFarmerByCNIC(dto.CNIC);
            if (user == null || user.RefreshToken != dto.RefreshToken || DateTime.UtcNow > user.RefreshTokenExpiry)
                return BadRequest("Invalid or expired refresh token");

            var newToken = _jwtService.GenerateToken(dto.CNIC, user.Role, user.Name, user.Mobile, user.Region);
            var newRefreshToken = _jwtService.GenerateRefreshToken();

            user.RefreshToken = newRefreshToken;
            user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);
            _farmerRepo.UpdateFarmer(user);
            _farmerRepo.SaveChanges();

            return Ok(new { token = newToken, refreshToken = newRefreshToken });
        }

        // ✅ Farmer profile (Farmer-only)
        [Authorize(Roles = "Farmer")]
        [HttpGet("profile")]
        public IActionResult GetProfile()
        {
            var cnic = User.FindFirstValue(JwtRegisteredClaimNames.Sub)
                       ?? User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (string.IsNullOrEmpty(cnic))
                return Unauthorized("Invalid token");

            var farmer = _farmerRepo.GetFarmerByCNIC(cnic);
            if (farmer == null)
                return NotFound("Farmer not found");

            return Ok(new
            {
                farmer.CNIC,
                farmer.Name,
                farmer.Mobile,
                farmer.Region,
                farmer.IsVerified
            });
        }

        // ✅ Admin-only endpoint
        [Authorize(Roles = "Admin")]
        [HttpGet("admin-dashboard")]
        public IActionResult GetAdminDashboard()
        {
            return Ok(new
            {
                message = "Welcome Admin, you have full access!",
                timestamp = DateTime.UtcNow
            });
        }
    }
}