using Todo.TaskService.Models;

namespace Todo.TaskService.DTOs;

public record UpdateTaskStatusDto(Models.TaskStatus Status);