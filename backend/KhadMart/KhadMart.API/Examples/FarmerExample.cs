using System;
using KhadMart.API.Models;
using Swashbuckle.AspNetCore.Filters;

namespace KhadMart.API.Examples
{
    public class FarmerExample : IExamplesProvider<Farmer>
    {
        public Farmer GetExamples()
        {
            return new Farmer
            {
                CNIC = "12345-6789012-3",
                Name = "Ali Khan",
                Mobile = "03001234567",
                Region = "Multan",
                Role = "Farmer",
                IsVerified = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
        }
    }
}