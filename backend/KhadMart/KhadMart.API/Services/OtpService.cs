using System;
using System.Security.Cryptography;
using System.Threading.Tasks;
using KhadMart.API.Models;
using KhadMart.API.Repositories;

namespace KhadMart.API.Services
{
    public interface IOtpService
    {
        Task<string> GenerateOtpAsync(Farmer farmer, int expiryMinutes = 5);
        bool VerifyOtp(Farmer farmer, string otp);
    }

    public class OtpService : IOtpService
    {
        private readonly ISmsService _smsService;
        private readonly IFarmerRepository _farmerRepo;

        public OtpService(ISmsService smsService, IFarmerRepository farmerRepo)
        {
            _smsService = smsService;
            _farmerRepo = farmerRepo;
        }

        // ✅ Generate OTP, save in Farmer, send via SMS
        public async Task<string> GenerateOtpAsync(Farmer farmer, int expiryMinutes = 5)
        {
            if (farmer == null) throw new ArgumentNullException(nameof(farmer));

            // Random 6-digit OTP
            var otp = RandomNumberGenerator.GetInt32(100000, 999999).ToString();

            farmer.OTP = otp;
            farmer.OtpExpiry = DateTime.UtcNow.AddMinutes(expiryMinutes);
            farmer.LastOtpSent = DateTime.UtcNow;
            farmer.UpdatedAt = DateTime.UtcNow;

            _farmerRepo.UpdateFarmer(farmer);
            _farmerRepo.SaveChanges();

            // Send OTP via SMS
            var sent = await _smsService.SendOtpAsync(farmer.Mobile, otp);

            if (!sent)
                throw new Exception("Failed to send OTP via SMS provider");

            return otp;
        }

        // ✅ Verify OTP
        public bool VerifyOtp(Farmer farmer, string otp)
        {
            if (farmer == null) return false;
            if (string.IsNullOrEmpty(farmer.OTP) || farmer.OtpExpiry == null) return false;

            var isValid = farmer.OTP == otp && farmer.OtpExpiry > DateTime.UtcNow;

            if (isValid)
            {
                farmer.IsVerified = true;
                farmer.OTP = null; // ✅ Invalidate OTP after successful verification
                farmer.OtpExpiry = null;
                farmer.UpdatedAt = DateTime.UtcNow;

                _farmerRepo.UpdateFarmer(farmer);
                _farmerRepo.SaveChanges();
            }

            return isValid;
        }
    }
}