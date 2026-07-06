namespace Todo.Contracts.Events;

public record TaskStatusChangedEvent
{
    public Guid TaskId { get; init; }
    public string TaskTitle { get; init; } = string.Empty;
    public string NewStatus { get; init; } = string.Empty;
    public string WorkerName { get; init; } = string.Empty;
    
    // The target of this notification (the Admin who needs to see it)
    public Guid AdminUserId { get; init; } 
}