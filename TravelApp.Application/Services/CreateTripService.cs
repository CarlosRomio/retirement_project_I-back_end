using TravelApp.Domain.Entities;
using TravelApp.Application.Common.Interfaces;

namespace TravelApp.Application.Services;

public class CreateTripService
{
    private readonly ITripRepository _tripRepository;
    private readonly ITripMemberRepository _tripMemberRepository;
    private readonly EnsureUserExistsService _ensureUserExistsService;

    public CreateTripService(
        ITripRepository tripRepository,
        ITripMemberRepository tripMemberRepository,
        EnsureUserExistsService ensureUserExistsService)
    {
        _tripRepository = tripRepository;
        _tripMemberRepository = tripMemberRepository;
        _ensureUserExistsService = ensureUserExistsService;
    }

    public async Task<Trip> Execute(string name)
    {
        var user = await _ensureUserExistsService.Execute();

        var trip = new Trip
        {
            Id = Guid.NewGuid(),
            Name = name,
            CreatedByUserId = user.Id,
            CreatedAt = DateTime.UtcNow
        };

        await _tripRepository.Add(trip);

        var member = new TripMember
        {
            Id = Guid.NewGuid(),
            TripId = trip.Id,
            UserId = user.Id,
            JoinedAt = DateTime.UtcNow
        };

        await _tripMemberRepository.Add(member);

        return trip;
    }
}
