using MediatR;
using TicketingApiNet.Application.DTOs.Auth;

namespace TicketingApiNet.Application.Features.Auth.Queries.Login;

public record LoginQuery(string Email, string Password) : IRequest<AuthenticationResultDTO>;
