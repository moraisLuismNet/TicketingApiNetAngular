using System.Threading.Tasks;
using TicketingApiNet.Application.DTOs.User;

namespace TicketingApiNet.Application.Interfaces
{
    public interface IUserService
    {
        Task<UserDTO?> GetUserByIdAsync(int id);
    }
}
