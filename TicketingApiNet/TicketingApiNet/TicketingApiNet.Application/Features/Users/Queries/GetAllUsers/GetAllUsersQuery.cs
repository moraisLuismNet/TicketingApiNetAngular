using MediatR;
using TicketingApiNet.Application.DTOs.User;
using TicketingApiNet.Domain.Enums;

namespace TicketingApiNet.Application.Features.Users.Queries.GetAllUsers;


public record GetAllUsersQuery(UserRole? Role = null) : IRequest<IEnumerable<UserDTO>>;

