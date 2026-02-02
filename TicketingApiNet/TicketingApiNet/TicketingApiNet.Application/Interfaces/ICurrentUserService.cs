using System.Security.Claims;

namespace TicketingApiNet.Application.Interfaces;

public interface ICurrentUserService
{
    int? UserId { get; }
    string? UserEmail { get; }
    string? Role { get; }
}
