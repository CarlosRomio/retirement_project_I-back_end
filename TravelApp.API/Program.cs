using Microsoft.EntityFrameworkCore;
using TravelApp.Infrastructure.Data;
using TravelApp.Application.Common.Interfaces;
using TravelApp.Application.Services;
using TravelApp.API.Common;
using TravelApp.Infrastructure.Repositories;
using TravelApp.Application.DTOs.Trips;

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

builder.Services.AddScoped<ITripRepository, TripRepository>();

builder.Services.AddScoped<ITripMemberRepository, TripMemberRepository>();

builder.Services.AddScoped<CreateTripService>();

builder.Services.AddOpenApi();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();

app.MapPost("/trips", async (
    CreateTripService service,
    CreateTripRequest request) =>
{
    var trip = await service.Execute(request.Name);

    var response = TripMapper.ToResponse(trip);

    return Results.Created($"/trips/{trip.Id}", response);
});

app.Run();

public record CreateTripRequest(string Name);
