using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using KhadMart.API.Models;
using KhadMart.API.Repositories;
using KhadMart.API.Dtos; // ✅ ensure DTO namespace is imported

namespace KhadMart.API.Controllers
{
    [Authorize(Roles = "Admin")]
    [ApiController]
    [Route("api/[controller]")]
    public class FarmersController : ControllerBase
    {
        private readonly IFarmerRepository _farmerRepo;
        private readonly ILogger<FarmersController> _logger; // ✅ logging support

        public FarmersController(IFarmerRepository farmerRepo, ILogger<FarmersController> logger)
        {
            _farmerRepo = farmerRepo;
            _logger = logger;
        }

        /// <summary>
        /// Adds a new farmer to the system.
        /// </summary>
        [HttpPost("add")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> AddFarmer([FromBody] FarmerCreateDto dto)
        {
            if (dto == null || string.IsNullOrEmpty(dto.CNIC) || string.IsNullOrEmpty(dto.Name))
                return BadRequest("Invalid farmer details");

            var farmer = new Farmer
            {
                CNIC = dto.CNIC,
                Name = dto.Name,
                Mobile = dto.Mobile,
                Region = dto.Region,
                Role = dto.Role ?? "Farmer",
                IsVerified = dto.IsVerified,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            try
            {
                await _farmerRepo.AddFarmerAsync(farmer);
                await _farmerRepo.SaveChangesAsync();
                return Ok(new { message = "Farmer added successfully", farmerId = farmer.Id });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding farmer");
                return StatusCode(500, $"Error adding farmer: {ex.Message}");
            }
        }

        /// <summary>
        /// Retrieves all farmers in the system.
        /// </summary>
        [HttpGet("all")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetAllFarmers()
        {
            var farmers = await _farmerRepo.GetAllFarmersAsync();
            if (farmers == null || !farmers.Any())
                return NotFound("No farmers available");

            return Ok(farmers);
        }

        /// <summary>
        /// Retrieves a farmer by ID.
        /// </summary>
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> GetFarmerById(int id)
        {
            var farmer = await _farmerRepo.GetFarmerByIdAsync(id);
            if (farmer == null)
                return NotFound("Farmer not found");

            return Ok(farmer);
        }

        /// <summary>
        /// Updates an existing farmer.
        /// </summary>
        [HttpPut("update/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> UpdateFarmer(int id, [FromBody] BuildFarmerUpdateDto dto)
        {
            if (dto == null)
                return BadRequest("Invalid update payload");

            var farmer = await _farmerRepo.GetFarmerByIdAsync(id);
            if (farmer == null)
                return NotFound("Farmer not found");

            farmer.Name = dto.Name ?? farmer.Name;
            farmer.Mobile = dto.Mobile ?? farmer.Mobile;
            farmer.Region = dto.Region ?? farmer.Region;
            farmer.Role = dto.Role ?? farmer.Role;
            farmer.IsVerified = dto.IsVerified ?? farmer.IsVerified;
            farmer.UpdatedAt = DateTime.UtcNow;

            try
            {
                _farmerRepo.UpdateFarmer(farmer);
                await _farmerRepo.SaveChangesAsync();
                return Ok(new { message = "Farmer updated successfully", farmer });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating farmer {FarmerId}", id);
                return StatusCode(500, $"Error updating farmer: {ex.Message}");
            }
        }

        /// <summary>
        /// Deletes a farmer by ID.
        /// </summary>
        [HttpDelete("delete/{id}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<IActionResult> DeleteFarmer(int id)
        {
            var farmer = await _farmerRepo.GetFarmerByIdAsync(id);
            if (farmer == null)
                return NotFound("Farmer not found");

            _farmerRepo.DeleteFarmer(id);
            await _farmerRepo.SaveChangesAsync();

            return Ok(new { message = "Farmer deleted successfully" });
        }
    }
}
