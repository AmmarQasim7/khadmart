using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using KhadMart.API.Models;
using KhadMart.API.Repositories;

namespace KhadMart.API.Controllers
{
    [Authorize(Roles = "Admin")]
    [ApiController]
    [Route("api/[controller]")]
    public class NotificationController : ControllerBase
    {
        private readonly INotificationRepository _notificationRepo;

        public NotificationController(INotificationRepository notificationRepo)
        {
            _notificationRepo = notificationRepo;
        }

        /// <summary>
        /// Sends a new notification to a farmer.
        /// </summary>
        /// <param name="dto">Notification details including FarmerId, Message, and optional Status.</param>
        /// <returns>
        /// 200 OK: Notification sent successfully with notificationId.  
        /// 400 BadRequest: Invalid notification details.  
        /// 500 InternalServerError: Error while sending notification.
        /// </returns>
        [HttpPost("send")]
        public async Task<IActionResult> SendNotification([FromBody] NotificationCreateDto dto)
        {
            if (dto == null || string.IsNullOrEmpty(dto.Message) || dto.FarmerId <= 0)
                return BadRequest("Invalid notification details");

            var notification = new Notification
            {
                FarmerId = dto.FarmerId,
                Message = dto.Message,
                Status = string.IsNullOrEmpty(dto.Status) ? "Unread" : dto.Status,
                SentAt = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            try
            {
                await _notificationRepo.AddNotificationAsync(notification);
                await _notificationRepo.SaveChangesAsync();
                return Ok(new { message = "Notification sent successfully", notificationId = notification.Id });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error sending notification: {ex.Message}");
            }
        }

        /// <summary>
        /// Retrieves all notifications for a specific farmer.
        /// </summary>
        /// <param name="farmerId">The unique ID of the farmer.</param>
        /// <returns>
        /// 200 OK: List of notifications for the farmer.  
        /// 404 NotFound: No notifications found.
        /// </returns>
        [HttpGet("farmer/{farmerId}")]
        public async Task<IActionResult> GetFarmerNotifications(int farmerId)
        {
            var notifications = await _notificationRepo.GetNotificationsByFarmerAsync(farmerId);
            if (notifications == null || !notifications.Any())
                return NotFound("No notifications found for this farmer");

            return Ok(notifications);
        }

        /// <summary>
        /// Updates an existing notification by ID.
        /// </summary>
        /// <param name="id">The notification ID to update.</param>
        /// <param name="dto">Updated notification details including Message and Status.</param>
        /// <returns>
        /// 200 OK: Notification updated successfully.  
        /// 404 NotFound: Notification not found.  
        /// 500 InternalServerError: Error while updating notification.
        /// </returns>
        [HttpPut("update/{id}")]
        public async Task<IActionResult> UpdateNotification(int id, [FromBody] NotificationUpdateDto dto)
        {
            var notification = await _notificationRepo.GetNotificationByIdAsync(id);
            if (notification == null)
                return NotFound("Notification not found");

            notification.Status = dto.Status ?? notification.Status;
            notification.Message = dto.Message ?? notification.Message;
            notification.UpdatedAt = DateTime.UtcNow;

            try
            {
                _notificationRepo.UpdateNotification(notification);
                await _notificationRepo.SaveChangesAsync();
                return Ok(new { message = "Notification updated successfully", notification });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error updating notification: {ex.Message}");
            }
        }

        /// <summary>
        /// Deletes a notification by ID.
        /// </summary>
        /// <param name="id">The notification ID to delete.</param>
        /// <returns>
        /// 200 OK: Notification deleted successfully.  
        /// 404 NotFound: Notification not found.  
        /// 500 InternalServerError: Error while deleting notification.
        /// </returns>
        [HttpDelete("delete/{id}")]
        public async Task<IActionResult> DeleteNotification(int id)
        {
            var notification = await _notificationRepo.GetNotificationByIdAsync(id);
            if (notification == null)
                return NotFound("Notification not found");

            try
            {
                _notificationRepo.DeleteNotification(id);
                await _notificationRepo.SaveChangesAsync();
                return Ok(new { message = "Notification deleted successfully" });
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Error deleting notification: {ex.Message}");
            }
        }

        /// <summary>
        /// Retrieves all notifications in the system.
        /// </summary>
        /// <returns>
        /// 200 OK: List of all notifications.  
        /// 404 NotFound: No notifications available.
        /// </returns>
        [HttpGet("all")]
        public async Task<IActionResult> GetAllNotifications()
        {
            var notifications = await _notificationRepo.GetAllNotificationsAsync();
            if (notifications == null || !notifications.Any())
                return NotFound("No notifications available");

            return Ok(notifications);
        }
    }
}