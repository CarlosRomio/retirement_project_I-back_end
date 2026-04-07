using TravelApp.Application.Common.Interfaces;

namespace TravelApp.API.Common;

public class FakeCurrentUser : ICurrentUser
{
    public string ExternalId => "dev-user-123";
}
