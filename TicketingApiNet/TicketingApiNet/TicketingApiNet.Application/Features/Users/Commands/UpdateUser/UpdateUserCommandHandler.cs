using MediatR;
using TicketingApiNet.Application.DTOs.User;
using TicketingApiNet.Domain.Entities;
using TicketingApiNet.Domain.Interfaces;

namespace TicketingApiNet.Application.Features.Users.Commands.UpdateUser;

public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, UserDTO?>
{
    private readonly IRepository<User> _userRepository;

    public UpdateUserCommandHandler(IRepository<User> userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<UserDTO?> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _userRepository.GetByIdAsync(request.Id);
        if (user == null) return null;

        request.UpdateDto.UpdateEntity(user);
        await _userRepository.UpdateAsync(user);

        return UserDTO.FromEntity(user);
    }
}
