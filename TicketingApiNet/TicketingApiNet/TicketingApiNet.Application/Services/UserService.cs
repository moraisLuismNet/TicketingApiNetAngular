using System.Threading.Tasks;
using TicketingApiNet.Application.DTOs.User;
using TicketingApiNet.Application.Interfaces;
using TicketingApiNet.Domain.Entities;
using TicketingApiNet.Domain.Interfaces;

namespace TicketingApiNet.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IRepository<User> _userRepository;

        public UserService(IRepository<User> userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<UserDTO?> GetUserByIdAsync(int id)
        {
            var user = await _userRepository.GetByIdAsync(id);
            return UserDTO.FromEntity(user!);
        }
    }
}
