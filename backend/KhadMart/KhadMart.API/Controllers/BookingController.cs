using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using KhadMart.API.Models;
using KhadMart.API.Repositories;

namespace KhadMart.API.Controllers
{
    [Authorize(Roles = "Farmer")]
    [ApiController]
    [Route("api/[controller]")]
    public class BookingController : ControllerBase
    {
        private readonly IBookingRepository _repository;

        public BookingController(IBookingRepository repository)
        {
            _repository = repository;
        }

        /// <summary>
        /// Creates a new booking for a farmer.
        /// </summary>
        /// <param name="dto">Booking details including FarmerId, ProductId, Quantity, and Notes.</param>
        /// <returns>
        /// 200 OK: Booking created successfully with bookingId.  
        /// 400 BadRequest: Invalid booking details.  
        /// 500 InternalServerError: Error while creating booking.
        /// </returns>
        [HttpPost("create")]
        public async Task<IActionResult> CreateBooking([FromBody] BookingCreateDto dto)
        {
            if (dto == null || dto.Quantity <= 0)
                return BadRequest("Invalid booking details");

            var booking = new Booking
            {
                FarmerId = dto.FarmerId,
                ProductId = dto.ProductId,
                Quantity = dto.Quantity,
                Notes = dto.Notes,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow,
                Status = "Pending"
            };

            try
            {
                _repository.AddBooking(booking);
                _repository.SaveChanges();
                return Ok(new { message = "Booking created successfully", bookingId = booking.Id });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error creating booking: {ex.Message}");
            }
        }

        /// <summary>
        /// Retrieves all bookings for a specific farmer.
        /// </summary>
        /// <param name="farmerId">The unique ID of the farmer.</param>
        /// <returns>
        /// 200 OK: List of bookings for the farmer.  
        /// 404 NotFound: No bookings found.  
        /// </returns>
        [HttpGet("my-bookings/{farmerId}")]
        public async Task<IActionResult> GetBookings(int farmerId)
        {
            var bookings = await _repository.GetBookingsByFarmerAsync(farmerId);

            if (bookings == null || !bookings.Any())
                return NotFound("No bookings found for this farmer");

            return Ok(bookings);
        }

        /// <summary>
        /// Updates an existing booking if it is still pending.
        /// </summary>
        /// <param name="id">The booking ID to update.</param>
        /// <param name="dto">Updated booking details including Quantity and Notes.</param>
        /// <returns>
        /// 200 OK: Booking updated successfully.  
        /// 400 BadRequest: Only pending bookings can be updated.  
        /// 404 NotFound: Booking not found.  
        /// 500 InternalServerError: Error while updating booking.
        /// </returns>
        [HttpPut("update/{id}")]
        public async Task<IActionResult> UpdateBooking(int id, [FromBody] BookingUpdateDto dto)
        {
            var booking = await _repository.GetBookingByIdAsync(id);
            if (booking == null)
                return NotFound("Booking not found");

            if (booking.Status != "Pending")
                return BadRequest("Only pending bookings can be updated");

            booking.Quantity = dto.Quantity;
            booking.Notes = dto.Notes;
            booking.UpdatedAt = DateTime.UtcNow;

            try
            {
                _repository.UpdateBooking(booking);
                _repository.SaveChanges();
                return Ok(new { message = "Booking updated successfully", booking });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error updating booking: {ex.Message}");
            }
        }

        /// <summary>
        /// Cancels a booking if it is not approved.
        /// </summary>
        /// <param name="id">The booking ID to cancel.</param>
        /// <returns>
        /// 200 OK: Booking cancelled successfully.  
        /// 400 BadRequest: Approved bookings cannot be cancelled.  
        /// 404 NotFound: Booking not found.  
        /// 500 InternalServerError: Error while cancelling booking.
        /// </returns>
        [HttpDelete("cancel/{id}")]
        public async Task<IActionResult> CancelBooking(int id)
        {
            var booking = await _repository.GetBookingByIdAsync(id);
            if (booking == null)
                return NotFound("Booking not found");

            if (booking.Status == "Approved")
                return BadRequest("Approved bookings cannot be cancelled");

            booking.Status = "Cancelled";
            booking.UpdatedAt = DateTime.UtcNow;

            try
            {
                _repository.UpdateBooking(booking);
                _repository.SaveChanges();
                return Ok(new { message = "Booking cancelled successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error cancelling booking: {ex.Message}");
            }
        }
    }
}