using MediatR;
using TicketingApiNet.Application.DTOs.User;
using TicketingApiNet.Domain.Entities;
using TicketingApiNet.Domain.Interfaces;

namespace TicketingApiNet.Application.Features.Users.Queries.GetAllUsers;

public class GetAllUsersQueryHandler : IRequestHandler<GetAllUsersQuery, IEnumerable<UserDTO>>
{
    private readonly IRepository<User> _userRepository;

    public GetAllUsersQueryHandler(IRepository<User> userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<IEnumerable<UserDTO>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
    {
        var users = request.Role.HasValue 
            ? await _userRepository.FindAsync(u => u.Role == request.Role.Value)
            : await _userRepository.GetAllAsync();
            
        return users.Select(u => UserDTO.FromEntity(u));
    }

}
