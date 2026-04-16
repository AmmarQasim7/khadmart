using KhadMart.API.Models;
using Microsoft.EntityFrameworkCore;

namespace KhadMart.API.Data
{
    public static class DbSeeder
    {
        public static async Task SeedAsync(KhadMartDbContext context)
        {
            try
            {
                // ✅ Seed Farmers
                if (!await context.Farmers.AnyAsync())
                {
                    var farmers = new List<Farmer>
                    {
                        new Farmer { CNIC = "12345-6789012-3", Name = "Ali Khan", Mobile = "03001234567", Region = "Multan", Role = "Farmer", IsVerified = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                        new Farmer { CNIC = "98765-4321098-7", Name = "Admin User", Mobile = "03007654321", Region = "Lahore", Role = "Admin", IsVerified = true, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow }
                    };

                    await context.Farmers.AddRangeAsync(farmers);
                    await context.SaveChangesAsync();
                }

                // ✅ Seed Products
                if (!await context.Products.AnyAsync())
                {
                    var products = new List<Product>
                    {
                        new Product { Name = "Wheat Seeds", Category = ProductCategory.Seeds, Region = "Multan", Price = 5000, Stock = 100, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow },
                        new Product { Name = "Fertilizer Pack", Category = ProductCategory.Fertilizer, Region = "Lahore", Price = 2500, Stock = 50, CreatedAt = DateTime.UtcNow, UpdatedAt = DateTime.UtcNow }
                    };

                    await context.Products.AddRangeAsync(products);
                    await context.SaveChangesAsync();
                }

                // ✅ Get seeded Farmer & Product IDs safely
                var farmer = await context.Farmers.FirstOrDefaultAsync();
                var product = await context.Products.FirstOrDefaultAsync();

                if (farmer != null && product != null)
                {
                    // ✅ Seed Bookings
                    if (!await context.Bookings.AnyAsync())
                    {
                        var booking = new Booking
                        {
                            FarmerId = farmer.Id,
                            ProductId = product.Id,
                            Quantity = 10,
                            Status = "Pending",
                            CreatedAt = DateTime.UtcNow,
                            UpdatedAt = DateTime.UtcNow
                        };

                        await context.Bookings.AddAsync(booking);
                        await context.SaveChangesAsync();

                        // ✅ Seed Payments
                        if (!await context.Payments.AnyAsync())
                        {
                            var payment = new Payment
                            {
                                BookingId = booking.Id,
                                Amount = 50000,
                                Status = "Completed",
                                CreatedAt = DateTime.UtcNow,
                                UpdatedAt = DateTime.UtcNow
                            };

                            await context.Payments.AddAsync(payment);
                            await context.SaveChangesAsync();
                        }

                        // ✅ Seed Notifications
                        if (!await context.Notifications.AnyAsync())
                        {
                            var notification = new Notification
                            {
                                FarmerId = farmer.Id,
                                Message = "Your booking has been approved!",
                                Status = "Unread",
                                SentAt = DateTime.UtcNow,
                                CreatedAt = DateTime.UtcNow,
                                UpdatedAt = DateTime.UtcNow
                            };

                            await context.Notifications.AddAsync(notification);
                            await context.SaveChangesAsync();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // ✅ Error handling for recruiter polish
                Console.WriteLine($"[DbSeeder] Error while seeding data: {ex.Message}");
            }
        }
    }
}