using TravelApp.Domain.Entities;
using TravelApp.Application.Common.Interfaces;

namespace TravelApp.Application.Services;

public class EnsureUserExistsService
{
    private readonly IUserRepository _userRepository;
    private readonly ICurrentUser _currentUser;

    public EnsureUserExistsService(
        IUserRepository userRepository,
        ICurrentUser currentUser)
    {
        _userRepository = userRepository;
        _currentUser = currentUser;
    }

    public async Task<User> Execute()
    {
        var externalId = _currentUser.ExternalId;

        var user = await _userRepository.GetByExternalId(externalId);

        if (user != null)
            return user;

        user = new User
        {
            Id = Guid.NewGuid(),
            ExternalId = externalId,
            Name = "Novo usuário",
            Email = $"{externalId}@placeholder.com",
            CreatedAt = DateTime.UtcNow
        };

        await _userRepository.Add(user);

        return user;
    }
}
