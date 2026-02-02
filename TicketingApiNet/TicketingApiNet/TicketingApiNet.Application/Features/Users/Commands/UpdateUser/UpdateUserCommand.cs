using MediatR;
using TicketingApiNet.Application.DTOs.User;

namespace TicketingApiNet.Application.Features.Users.Commands.UpdateUser;

public record UpdateUserCommand(int Id, UpdateUserDTO UpdateDto) : IRequest<UserDTO?>;
