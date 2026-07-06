using System.ComponentModel.DataAnnotations;

namespace Todo.TaskService.Models;

public enum TaskStatus
{
    Todo,
    InProgress,
    Done
}

public class UserTask
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    [StringLength(200)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public Guid AssignedUserId { get; set; }

    // NEW COLUMN: Add this to store the name directly in the tasks database
    [Required]
    [StringLength(100)]
    public string AssignedUserName { get; set; } = string.Empty;

    [Required]
    public TaskStatus Status { get; set; } = TaskStatus.Todo;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
}