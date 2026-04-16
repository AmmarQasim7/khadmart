using System.Threading.Tasks;

namespace KhadMart.API.Services
{
    public interface ISmsService
    {
        // ✅ Send OTP to a mobile number
        Task<bool> SendOtpAsync(string mobile, string otp);

        // ✅ Send a generic SMS message (not just OTP)
        Task<bool> SendMessageAsync(string mobile, string message);

        // ✅ Send SMS with provider metadata (Twilio, JazzCash, Easypaisa, etc.)
        Task<bool> SendMessageWithProviderAsync(string mobile, string message, string provider);

        // ✅ Check SMS delivery status (optional)
        Task<string> GetDeliveryStatusAsync(string transactionId);
    }
}