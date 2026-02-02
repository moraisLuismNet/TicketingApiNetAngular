using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using TicketingApiNet.Domain.Entities;
using TicketingApiNet.Domain.Enums;
using TicketingApiNet.Domain.Interfaces;
using TicketingApiNet.Infrastructure.Persistence.Common;

namespace TicketingApiNet.Infrastructure.Persistence.Repositories
{
    public class EfTicketRepository : EfRepository<Ticket>, ITicketRepository
    {
        public EfTicketRepository(AppDbContext context) : base(context)
        {
        }

        public override async Task<IEnumerable<Ticket>> GetAllAsync()
        {
            return await _dbSet
                .Include(t => t.Creator)
                .Include(t => t.AssignedAgent)
                .ToListAsync();
        }

        public override async Task<IEnumerable<Ticket>> FindAsync(System.Linq.Expressions.Expression<System.Func<Ticket, bool>> predicate)
        {
            return await _dbSet
                .Where(predicate)
                .Include(t => t.Creator)
                .Include(t => t.AssignedAgent)
                .ToListAsync();
        }

        public override async Task<Ticket?> GetByIdAsync(int id)
        {
            return await _dbSet
                .Include(t => t.Creator)
                .Include(t => t.AssignedAgent)
                .Include(t => t.AssignedAgent)
                .Include(t => t.Attachments)
                    .ThenInclude(a => a.Uploader)
                .FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task<IEnumerable<Ticket>> GetTicketsByStatusAsync(TicketStatus status)
        {
            return await _dbSet
                .Where(t => t.Status == status)
                .Include(t => t.Creator)
                .Include(t => t.AssignedAgent)
                .ToListAsync();
        }

        public async Task<IEnumerable<Ticket>> GetTicketsByUserAsync(int userId)
        {
            return await _dbSet
                .Where(t => t.CreatorId == userId || t.AssignedAgentId == userId)
                .Include(t => t.Creator)
                .Include(t => t.AssignedAgent)
                .ToListAsync();
        }
    }
}
