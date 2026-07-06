using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Todo.NotificationService.Data;

namespace Todo.NotificationService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class NotificationsController : ControllerBase
{
    private readonly NotificationDbContext _dbContext;

    public NotificationsController(NotificationDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    // GET /api/notifications?userId=xxxx
    // Used by the client UI to poll for new alerts statelessly
    [HttpGet]
    public async Task<IActionResult> GetUnreadNotifications([FromQuery] Guid userId)
    {
        var alerts = await _dbContext.Notifications
            .Where(n => n.UserId == userId && !n.IsRead)
            .OrderByDescending(n => n.CreatedAt)
            .ToListAsync();

        return Ok(alerts);
    }

    // PATCH /api/notifications/{id}/read
    // Marks an alert as read when clicked under the bell icon
    [HttpPatch("{id}/read")]
    public async Task<IActionResult> MarkAsRead(Guid id)
    {
        var notification = await _dbContext.Notifications.FindAsync(id);

        if (notification == null)
        {
            return NotFound();
        }

        notification.IsRead = true;
        await _dbContext.SaveChangesAsync();

        return NoContent();
    }
}