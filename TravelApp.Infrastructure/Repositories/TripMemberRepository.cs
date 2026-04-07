using TravelApp.Application.Common.Interfaces;
using TravelApp.Domain.Entities;
using TravelApp.Infrastructure.Data;

namespace TravelApp.Infrastructure.Repositories;

public class TripMemberRepository : ITripMemberRepository
{
    private readonly AppDbContext _db;

    public TripMemberRepository(AppDbContext db)
    {
        _db = db;
    }

    public async Task Add(TripMember member)
    {
        _db.TripMembers.Add(member);
        await _db.SaveChangesAsync();
    }
}
