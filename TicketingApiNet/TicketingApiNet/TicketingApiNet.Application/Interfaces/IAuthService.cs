using System.Threading.Tasks;
using TicketingApiNet.Application.DTOs.Auth;
using TicketingApiNet.Application.DTOs.User;

namespace TicketingApiNet.Application.Interfaces
{
    public interface IAuthService
    {
        Task<AuthenticationResultDTO> LoginAsync(LoginDTO loginDto);
        Task<UserDTO> RegisterAsync(RegisterDTO registerDto);
    }
}
