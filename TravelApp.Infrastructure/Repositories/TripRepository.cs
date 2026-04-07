using TravelApp.Application.Common.Interfaces;
using TravelApp.Domain.Entities;
using TravelApp.Infrastructure.Data;

namespace TravelApp.Infrastructure.Repositories;

public class TripRepository : ITripRepository
{
    private readonly AppDbContext _db;

    public TripRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task Add(Trip trip)
    {
        _db.Trips.Add(trip);
        await _db.SaveChangesAsync();
    }
}
