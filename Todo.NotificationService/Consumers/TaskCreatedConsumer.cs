using MassTransit;
using Todo.NotificationService.Data;
using Todo.NotificationService.Models;
using Todo.Contracts.Events;

namespace Todo.NotificationService.Consumers;

public class TaskCreatedConsumer : IConsumer<TaskCreatedEvent>
{
    private readonly NotificationDbContext _dbContext;
    private readonly ILogger<TaskCreatedConsumer> _logger;

    public TaskCreatedConsumer(NotificationDbContext dbContext, ILogger<TaskCreatedConsumer> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<TaskCreatedEvent> context)
    {
        var message = context.Message;
        _logger.LogInformation($"[RECEIVED EVENT] Task created: {message.Title} for {message.AssignedUserName}");

        // Create the in-app alert row for the Bell Icon table
        var notification = new InAppNotification
        {
            Id = Guid.NewGuid(),
            UserId = message.AssignedUserId,
            Message = $"Hey {message.AssignedUserName}, you have been assigned a new task: '{message.Title}'",
            IsRead = false,
            CreatedAt = DateTime.UtcNow
        };

        _dbContext.Notifications.Add(notification);
        await _dbContext.SaveChangesAsync();
        
        _logger.LogInformation($"[SUCCESS] Saved notification alert for User: {message.AssignedUserId}");
    }
}