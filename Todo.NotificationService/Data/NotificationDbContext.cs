using Microsoft.EntityFrameworkCore;
using Todo.NotificationService.Models;
using MassTransit; 

namespace Todo.NotificationService.Data;

public class NotificationDbContext : DbContext
{
    public NotificationDbContext(DbContextOptions<NotificationDbContext> options) : base(options)
    {
    }

    public DbSet<InAppNotification> Notifications { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<InAppNotification>().ToTable("Notifications");

        // NEW: Tell EF Core to build MassTransit's Inbox/Outbox tables inside this database
        modelBuilder.AddInboxStateEntity();
        modelBuilder.AddOutboxMessageEntity();
        modelBuilder.AddOutboxStateEntity();
    }
}