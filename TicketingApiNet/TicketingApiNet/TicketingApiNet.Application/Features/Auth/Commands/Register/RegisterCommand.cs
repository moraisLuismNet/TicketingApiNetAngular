using MediatR;
using TicketingApiNet.Application.DTOs.Auth;

namespace TicketingApiNet.Application.Features.Auth.Commands.Register;

public record RegisterCommand(
    string Username,
    string FullName,
    string Email, 
    string Password
) : IRequest<AuthenticationResultDTO>;
