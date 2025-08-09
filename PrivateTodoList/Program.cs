using Microsoft.OpenApi.Models;
using Microsoft.EntityFrameworkCore;
using PrivateTodoList.Data;
using Microsoft.AspNetCore.Identity;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<TareasDb>(opt =>
    opt.UseSqlite("Data Source=tareas.db")); // Add services to the container for Entity Framework Core with SQLite

builder.Services.AddIdentityApiEndpoints<IdentityUser>()
    .AddEntityFrameworkStores<TareasDb>(); // Add services to the container for Identity API endpoints

builder.Services.AddAuthorization(); // Add services to the container for authorization

builder.Services.AddControllers(); // Add services to the container for controllers

builder.Services.AddEndpointsApiExplorer(); // Add services to the container for API exploration

builder.Services.AddSwaggerGen(c => // Configure Swagger
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "MiniAPI", Version = "v1" }); 
});

var app = builder.Build(); // Build the application

if (app.Environment.IsDevelopment()) // Check if the environment is development
{
    app.UseSwagger();

    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "MiniAPI v1"));
}

app.UseHttpsRedirection(); // Enable HTTPS redirection

app.UseAuthorization(); // Enable authorization middleware

app.MapControllers(); // Map controllers to endpoints

app.MapGroup("identity") // Map identity endpoints
    .MapIdentityApi<IdentityUser>();

app.Run(); // Run the application
