using System;
using System.Threading.Tasks;
using TicketingApiNet.Application.DTOs.Auth;
using TicketingApiNet.Application.DTOs.User;
using TicketingApiNet.Application.Interfaces;
using TicketingApiNet.Domain.Entities;
using TicketingApiNet.Domain.Interfaces;
using TicketingApiNet.Application.Interfaces.Authentication;

namespace TicketingApiNet.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IRepository<User> _userRepository;
        private readonly IJwtTokenGenerator _jwtTokenGenerator;

        public AuthService(IRepository<User> userRepository, IJwtTokenGenerator jwtTokenGenerator)
        {
            _userRepository = userRepository;
            _jwtTokenGenerator = jwtTokenGenerator;
        }

        public async Task<AuthenticationResultDTO> LoginAsync(LoginDTO loginDto)
        {
            var users = await _userRepository.FindAsync(u => u.Email == loginDto.Email);
            var user = System.Linq.Enumerable.FirstOrDefault(users);

            if (user == null || !BCrypt.Net.BCrypt.Verify(loginDto.Password, user.PasswordHash))
            {
                throw new Exception("Invalid credentials");
            }

            var token = _jwtTokenGenerator.GenerateToken(user);
            return new AuthenticationResultDTO(UserDTO.FromEntity(user), token);
        }

        public async Task<UserDTO> RegisterAsync(RegisterDTO registerDto)
        {
            var existing = await _userRepository.FindAsync(u => u.Email == registerDto.Email);
            if (System.Linq.Enumerable.Any(existing))
            {
                throw new Exception("User already exists");
            }

            var user = registerDto.ToEntity();
            user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(registerDto.Password);
            user.Role = Domain.Enums.UserRole.Customer; // Default
            user.IsActive = true;

            await _userRepository.AddAsync(user);

            return UserDTO.FromEntity(user);
        }
    }
}
