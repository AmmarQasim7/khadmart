using System;
using System.Threading.Tasks;

namespace KhadMart.API.Services
{
    public class SmsService : ISmsService
    {
        private readonly string _provider;

        public SmsService(string provider = "LocalGateway")
        {
            _provider = provider;
        }

        // ✅ Send OTP
        public async Task<bool> SendOtpAsync(string mobile, string otp)
        {
            try
            {
                await Task.Run(() =>
                {
                    Console.WriteLine($"[{_provider}] Sending OTP {otp} to mobile {mobile}");
                });

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[{_provider}] Failed to send OTP: {ex.Message}");
                return false;
            }
        }

        // ✅ Send generic SMS message
        public async Task<bool> SendMessageAsync(string mobile, string message)
        {
            try
            {
                await Task.Run(() =>
                {
                    Console.WriteLine($"[{_provider}] Sending message '{message}' to mobile {mobile}");
                });

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[{_provider}] Failed to send message: {ex.Message}");
                return false;
            }
        }

        // ✅ Send SMS with provider metadata
        public async Task<bool> SendMessageWithProviderAsync(string mobile, string message, string provider)
        {
            try
            {
                await Task.Run(() =>
                {
                    Console.WriteLine($"[{provider}] Sending message '{message}' to mobile {mobile}");
                });

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[{provider}] Failed to send message: {ex.Message}");
                return false;
            }
        }

        // ✅ Check SMS delivery status (mock implementation)
        public async Task<string> GetDeliveryStatusAsync(string transactionId)
        {
            return await Task.Run(() =>
            {
                Console.WriteLine($"[{_provider}] Checking delivery status for TransactionId: {transactionId}");
                return "Delivered"; // Mock response
            });
        }
    }
}