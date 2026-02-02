using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using MediatR;
using TicketingApiNet.Application.DTOs.Auth;
using TicketingApiNet.Application.DTOs.User;
using TicketingApiNet.Application.Interfaces.Authentication;
using TicketingApiNet.Domain.Entities;
using TicketingApiNet.Domain.Enums;
using TicketingApiNet.Domain.Interfaces;

namespace TicketingApiNet.Application.Features.Auth.Commands.Register;

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, AuthenticationResultDTO>
{
    private readonly IRepository<User> _userRepository;
    private readonly IJwtTokenGenerator _jwtTokenGenerator;

    public RegisterCommandHandler(IRepository<User> userRepository, IJwtTokenGenerator jwtTokenGenerator)
    {
        _userRepository = userRepository;
        _jwtTokenGenerator = jwtTokenGenerator;
    }

    public async Task<AuthenticationResultDTO> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var existingUser = (await _userRepository.FindAsync(u => u.Email == request.Email)).FirstOrDefault();
        if (existingUser != null)
        {
            throw new Exception("User already exists");
        }

        var user = new User
        {
            Username = request.Username,
            FullName = request.FullName,
            Email = request.Email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            Role = UserRole.Customer,
            IsActive = true
        };

        // If User entity has separate FullName logic or fields, I'll adjustment.
        // Earlier I saw User.cs only has FullName. I should check User.cs again to see if it has FirstName/LastName.
        // It had `FullName`. So I should combine them.

        await _userRepository.AddAsync(user);

        var token = _jwtTokenGenerator.GenerateToken(user);
        var userDTO = UserDTO.FromEntity(user);

        return new AuthenticationResultDTO(userDTO, token);
    }
}
