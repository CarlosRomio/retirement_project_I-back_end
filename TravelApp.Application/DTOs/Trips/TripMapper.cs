using TravelApp.Domain.Entities;

namespace TravelApp.Application.DTOs.Trips;

public static class TripMapper
{
    public static TripResponse ToResponse(Trip trip)
    {
        return new TripResponse
        {
            Id = trip.Id,
            Name = trip.Name,
            CreatedAt = trip.CreatedAt
        };
    }
}
