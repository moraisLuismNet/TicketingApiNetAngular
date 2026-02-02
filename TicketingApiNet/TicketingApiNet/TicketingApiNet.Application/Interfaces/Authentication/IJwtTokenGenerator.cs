using TicketingApiNet.Domain.Entities;

namespace TicketingApiNet.Application.Interfaces.Authentication;

public interface IJwtTokenGenerator
{
    string GenerateToken(User user);
}
