using Microsoft.EntityFrameworkCore;
using Todo.TaskService.Models;

namespace Todo.TaskService.Data;

public class TaskDbContext : DbContext
{
    public TaskDbContext(DbContextOptions<TaskDbContext> options) : base(options)
    {
    }

    public DbSet<UserTask> Tasks { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // Explicitly map our entity to the 'Tasks' table 
        // inside our dedicated 'todo_tasks' MySQL database
        modelBuilder.Entity<UserTask>().ToTable("Tasks");
    }
}