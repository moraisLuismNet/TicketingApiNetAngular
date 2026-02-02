using Microsoft.EntityFrameworkCore;
using TicketingApiNet.Domain.Entities;
using TicketingApiNet.Domain.Interfaces;
using TicketingApiNet.Infrastructure.Persistence.Common;

namespace TicketingApiNet.Infrastructure.Persistence.Repositories
{
    public class EfAuditLogRepository : EfRepository<AuditLog>, IAuditLogRepository
    {
        public EfAuditLogRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<IEnumerable<AuditLog>> GetAllWithUsersAsync()
        {
            return await _dbSet.Include(a => a.User).ToListAsync();
        }
    }
}
