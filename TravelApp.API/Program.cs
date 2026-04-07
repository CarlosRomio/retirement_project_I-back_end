using Microsoft.EntityFrameworkCore;
using TravelApp.Infrastructure.Data;
using TravelApp.Application.Common.Interfaces;
using TravelApp.Application.Services;
using TravelApp.API.Common;
using TravelApp.Infrastructure.Repositories;

var builder = WebApplication.CreateBuilder(args);

var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new Exception("Connection string 'DefaultConnection' not found.");

// Database
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseNpgsql(connectionString));


builder.Services.AddScoped<IUserRepository, UserRepository>();

builder.Services.AddScoped<EnsureUserExistsService>();

// Current User (mock for now)
builder.Services.AddScoped<ICurrentUser, FakeCurrentUser>();

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.Run();
