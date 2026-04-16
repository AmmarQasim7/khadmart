using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using KhadMart.API.Data;
using KhadMart.API.Repositories;
using Microsoft.EntityFrameworkCore;
using KhadMart.API.Models;

namespace KhadMart.API.Controllers
{
    [Authorize(Roles = "Admin")]
    [ApiController]
    [Route("api/[controller]")]
    public class AdminController : ControllerBase
    {
        private readonly KhadMartDbContext _context;
        private readonly IFarmerRepository _farmerRepo;
        private readonly ILogger<AdminController> _logger;

        // ✅ Constructor injection
        public AdminController(KhadMartDbContext context, IFarmerRepository farmerRepo, ILogger<AdminController> logger)
        {
            _context = context;
            _farmerRepo = farmerRepo;
            _logger = logger;
        }

        /// <summary>
        /// Admin dashboard stats.
        /// </summary>
        [HttpGet("dashboard")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public IActionResult Dashboard()
        {
            return Ok(new
            {
                message = "Welcome Admin!",
                stats = new
                {
                    totalFarmers = _context.Farmers.Count(),
                    verifiedFarmers = _context.Farmers.Count(f => f.IsVerified),
                    pendingVerifications = _context.Farmers.Count(f => !f.IsVerified)
                }
            });
        }

        /// <summary>
        /// Approves a farmer by CNIC.
        /// </summary>
        [HttpPost("approve-farmer/{cnic}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> ApproveFarmer(string cnic)
        {
            try
            {
                var farmer = await _farmerRepo.GetFarmerByCNICAsync(cnic); // ✅ async call
                if (farmer == null)
                    return NotFound("Farmer not found");

                farmer.IsVerified = true;
                farmer.UpdatedAt = DateTime.UtcNow;

                await _farmerRepo.SaveChangesAsync();
                return Ok(new { message = $"Farmer {cnic} approved successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error approving farmer {CNIC}", cnic);
                return StatusCode(500, $"Error approving farmer: {ex.Message}");
            }
        }

        /// <summary>
        /// Retrieves all bookings with farmer info.
        /// </summary>
        [HttpGet("bookings")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public async Task<IActionResult> GetAllBookings()
        {
            var bookings = await _context.Bookings
                .Include(b => b.Farmer)
                .ToListAsync();

            return Ok(bookings);
        }

        /// <summary>
        /// Approves a booking by ID.
        /// </summary>
        [HttpPost("approve-booking/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> ApproveBooking(int id)
        {
            var booking = await _context.Bookings.FirstOrDefaultAsync(b => b.Id == id);
            if (booking == null)
                return NotFound("Booking not found");

            booking.Status = "Approved";
            await _context.SaveChangesAsync();

            return Ok(new { message = $"Booking {id} approved successfully" });
        }

        /// <summary>
        /// Rejects a booking by ID.
        /// </summary>
        [HttpPost("reject-booking/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> RejectBooking(int id)
        {
            var booking = await _context.Bookings.FirstOrDefaultAsync(b => b.Id == id);
            if (booking == null)
                return NotFound("Booking not found");

            booking.Status = "Rejected";
            await _context.SaveChangesAsync();

            return Ok(new { message = $"Booking {id} rejected successfully" });
        }

        /// <summary>
        /// Generates admin reports.
        /// </summary>
        [HttpGet("reports")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        public IActionResult GetReports()
        {
            var report = new ReportDto
            {
                TotalFarmers = _context.Farmers.Count(),
                VerifiedFarmers = _context.Farmers.Count(f => f.IsVerified),
                TotalBookings = _context.Bookings.Count(),
                ApprovedBookings = _context.Bookings.Count(b => b.Status == "Approved"),
                RejectedBookings = _context.Bookings.Count(b => b.Status == "Rejected"),
                TotalPayments = _context.Payments.Sum(p => p.Amount),
                SeasonalDemand = _context.Bookings
                    .GroupBy(b => b.BookingDate.Month)
                    .ToDictionary(g => $"Month {g.Key}", g => g.Count())
            };

            return Ok(report);
        }
    }
}
