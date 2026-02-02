using System.Collections.Generic;
using System.Threading.Tasks;
using TicketingApiNet.Domain.Entities;

namespace TicketingApiNet.Domain.Interfaces
{
    public interface ITicketRepository : IRepository<Ticket>
    {
        Task<IEnumerable<Ticket>> GetTicketsByStatusAsync(Enums.TicketStatus status);
        Task<IEnumerable<Ticket>> GetTicketsByUserAsync(int userId);
    }
}
