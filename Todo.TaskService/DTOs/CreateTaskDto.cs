using System.ComponentModel.DataAnnotations;

namespace Todo.TaskService.DTOs;

public record CreateTaskDto(
    [Required][StringLength(200)] string Title,
    [Required] Guid AssignedUserId,
    [Required][StringLength(100)] string AssignedUserName
);