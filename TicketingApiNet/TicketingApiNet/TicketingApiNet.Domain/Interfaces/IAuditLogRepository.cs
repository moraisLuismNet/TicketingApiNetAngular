using TicketingApiNet.Domain.Entities;

namespace TicketingApiNet.Domain.Interfaces
{
    public interface IAuditLogRepository : IRepository<AuditLog>
    {
        Task<IEnumerable<AuditLog>> GetAllWithUsersAsync();
    }
}
