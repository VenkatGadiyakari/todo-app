namespace Todo.NotificationService.Contracts;
public record TaskCreatedEvent
{
    public Guid TaskId { get; init; }
    public string Title { get; init; } = string.Empty;
    public Guid AssignedUserId { get; init; }
    public string AssignedUserName { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; }
}