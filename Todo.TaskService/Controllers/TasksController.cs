using MassTransit;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Todo.TaskService.Data;
using Todo.TaskService.DTOs;
using Todo.TaskService.Models;
using Todo.Contracts.Events;
using Microsoft.AspNetCore.Authorization;

namespace Todo.TaskService.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private readonly TaskDbContext _dbContext;
    private readonly IPublishEndpoint _publishEndpoint;

    public TasksController(TaskDbContext dbContext, IPublishEndpoint publishEndpoint)
    {
        _dbContext = dbContext;
        _publishEndpoint = publishEndpoint;
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> CreateTask([FromBody] CreateTaskDto dto)
    {
        var task = new UserTask
        {
            Id = Guid.NewGuid(),
            Title = dto.Title,
            AssignedUserId = dto.AssignedUserId,
            AssignedUserName = dto.AssignedUserName, // Map the new field here!
            Status = Models.TaskStatus.Todo,
            CreatedAt = DateTime.UtcNow
        };

        _dbContext.Tasks.Add(task);
        await _dbContext.SaveChangesAsync();

        await _publishEndpoint.Publish<TaskCreatedEvent>(new
        {
            TaskId = task.Id,
            Title = task.Title,
            AssignedUserId = task.AssignedUserId,
            AssignedUserName = task.AssignedUserName, 
            CreatedAt = task.CreatedAt
        });

        
        return CreatedAtAction(nameof(GetDashboardTasks), new { id = task.Id }, task);
    }
    

    // 2. GET DASHBOARD (Admin Stateless Polling Workflow)
    [HttpGet("dashboard")]
    [Authorize]
    public async Task<IActionResult> GetDashboardTasks()
    {
        // For now, we query MySQL directly. 
        // Later we can cache this in Redis to optimize the polling speed.
        var tasks = await _dbContext.Tasks
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();

        return Ok(tasks);
    }

    // 3. UPDATE STATUS (User Kanban Board Workflow)
    [HttpPatch("{id}/status")] // Mapping HTTP PATCH
    [Authorize(Roles = "Admin,User")]
    public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateTaskStatusDto dto)
    {
        var task = await _dbContext.Tasks.FindAsync(id);
        
        if (task == null)
        {
            return NotFound(new { Message = $"Task with ID {id} not found." });
        }

        // var oldStatus = task.Status;
        task.Status = dto.Status;
        task.UpdatedAt = DateTime.UtcNow;

        await _dbContext.SaveChangesAsync();

        // TODO: Publish TaskStatusChangedEvent to Message Broker here later!
        await _publishEndpoint.Publish<TaskStatusChangedEvent>(new
        {
            TaskId = task.Id,
            TaskTitle = task.Title,
            NewStatus = task.Status.ToString(),
            WorkerName = task.AssignedUserName, // For now, assuming the assigned worker updated it
            
            // Mock Admin ID who created or manages the task
            AdminUserId = Guid.Parse("11111111-1111-1111-1111-111111111111") 
        });

        return NoContent();
    }
}