using MassTransit;
using Microsoft.EntityFrameworkCore;
using Todo.NotificationService.Data;
using Todo.NotificationService.Consumers;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

builder.Services.AddControllers();

builder.Services.AddMassTransit(x=>
{
    x.AddConsumer<TaskCreatedConsumer>();
    x.AddConsumer<TaskStatusChangedConsumer>();

    // x.AddEntityFrameworkOutbox<NotificationDbContext>(o=>
    // {
    //     o.UseMySql();
    //     o.UseBusOutbox();
    // });

    // x.AddConfigureEndpointsCallback((context, name, cfg) =>
    // {
    //     cfg.UseEntityFrameworkOutbox<NotificationDbContext>(context);
    // });


    x.UsingRabbitMq((context, cfg) =>
    {
        cfg.Host("localhost", 5672, "/", h =>
        {
            h.Username("guest");
            h.Password("guest");
        });

        cfg.ConfigureEndpoints(context);
        cfg.UseMessageRetry(r => 
        {
            // Retry 3 times, waiting 5 seconds between each attempt
            r.Interval(3, TimeSpan.FromSeconds(5)); 
        });
    });
});

var connectionString = "Server=localhost;Port=3306;Database=todo_notifications;Uid=root;Pwd=YourSecureRootPassword;";
builder.Services.AddDbContext<NotificationDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

var app = builder.Build();

// // Configure the HTTP request pipeline.
// if (app.Environment.IsDevelopment())
// {
//     app.MapOpenApi();
// }

app.UseHttpsRedirection();

app.MapControllers();

app.Run();
