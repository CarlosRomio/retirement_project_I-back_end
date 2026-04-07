using TravelApp.Domain.Entities;

namespace TravelApp.Application.Common.Interfaces;

public interface ITripRepository
{
    Task Add(Trip trip);
}
