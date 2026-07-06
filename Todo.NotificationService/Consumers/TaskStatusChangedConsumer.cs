using MassTransit;
using Todo.NotificationService.Data;
using Todo.NotificationService.Models;
using Todo.Contracts.Events;

namespace Todo.NotificationService.Consumers;

public class TaskStatusChangedConsumer : IConsumer<TaskStatusChangedEvent>
{
    private readonly NotificationDbContext _dbContext;
    private readonly ILogger<TaskStatusChangedConsumer> _logger;

    public TaskStatusChangedConsumer(NotificationDbContext dbContext, ILogger<TaskStatusChangedConsumer> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<TaskStatusChangedEvent> context)
    {
        var message = context.Message;
        _logger.LogInformation($"[RECEIVED STATUS EVENT] Task '{message.TaskTitle}' moved to {message.NewStatus}");

        // Build the alert targeted specifically to the Admin's User ID
        var notification = new InAppNotification
        {
            Id = Guid.NewGuid(),
            UserId = message.AdminUserId, // The Admin gets this alert!
            Message = $"Worker {message.WorkerName} updated task '{message.TaskTitle}' to '{message.NewStatus}'.",
            IsRead = false,
            CreatedAt = DateTime.UtcNow
        };

        _dbContext.Notifications.Add(notification);
        await _dbContext.SaveChangesAsync();

        _logger.LogInformation($"[SUCCESS] Saved status update alert for Admin: {message.AdminUserId}");
    }
}