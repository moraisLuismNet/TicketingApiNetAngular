using System.Collections.Generic;
using System.Threading.Tasks;
using MongoDB.Driver;
using TicketingApiNet.Domain.Entities;
using TicketingApiNet.Domain.Enums;
using TicketingApiNet.Domain.Interfaces;

namespace TicketingApiNet.Infrastructure.Persistence.MongoDb
{
    public class MongoTicketRepository : MongoRepository<Ticket>, ITicketRepository
    {
        public MongoTicketRepository(IMongoDatabase database) : base(database, "Tickets")
        {
        }

        public async Task<IEnumerable<Ticket>> GetTicketsByStatusAsync(TicketStatus status)
        {
            return await _collection.Find(t => t.Status == status).ToListAsync();
        }

        public async Task<IEnumerable<Ticket>> GetTicketsByUserAsync(int userId)
        {
            return await _collection.Find(t => t.CreatorId == userId || t.AssignedAgentId == userId).ToListAsync();
        }
    }
}
