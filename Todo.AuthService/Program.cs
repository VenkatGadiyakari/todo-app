using Microsoft.EntityFrameworkCore;
using Todo.AuthService.Data;
var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddControllers();


// Connect specifically to our 'todo_auth' MySQL database pool
var connectionString = "Server=localhost;Port=3306;Database=todo_auth;Uid=root;Pwd=YourSecureRootPassword;";
builder.Services.AddDbContext<AuthDbContext>(options =>
    options.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString)));

var app = builder.Build();

// // Configure the HTTP request pipeline.
// if (app.Environment.IsDevelopment())
// {
//     app.MapOpenApi();
// }


app.MapControllers();
app.UseHttpsRedirection();


app.Run();

