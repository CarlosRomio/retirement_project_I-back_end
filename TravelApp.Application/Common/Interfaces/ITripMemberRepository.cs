using TravelApp.Domain.Entities;

namespace TravelApp.Application.Common.Interfaces;

public interface ITripMemberRepository
{
    Task Add(TripMember member);
}
