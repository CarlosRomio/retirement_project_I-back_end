using TravelApp.Domain.Entities;

namespace TravelApp.Application.Common.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByExternalId(string externalId);
    Task Add(User user);
}
