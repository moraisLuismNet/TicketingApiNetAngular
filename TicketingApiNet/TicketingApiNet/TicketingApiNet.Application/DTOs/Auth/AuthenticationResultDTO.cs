using TicketingApiNet.Application.DTOs.User;

namespace TicketingApiNet.Application.DTOs.Auth;

public record AuthenticationResultDTO(
    UserDTO User,
    string Token
);
