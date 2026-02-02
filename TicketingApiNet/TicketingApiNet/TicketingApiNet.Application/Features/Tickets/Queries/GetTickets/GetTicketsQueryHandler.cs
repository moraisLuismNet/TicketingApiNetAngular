using MediatR;
using TicketingApiNet.Application.DTOs.Ticket;
using TicketingApiNet.Domain.Entities;
using TicketingApiNet.Domain.Interfaces;

namespace TicketingApiNet.Application.Features.Tickets.Queries.GetTickets;

public class GetTicketsQueryHandler : IRequestHandler<GetTicketsQuery, IEnumerable<TicketDTO>>
{
    private readonly ITicketRepository _ticketRepository;

    public GetTicketsQueryHandler(ITicketRepository repository)
    {
        _ticketRepository = repository;
    }

    public async Task<IEnumerable<TicketDTO>> Handle(GetTicketsQuery request, CancellationToken cancellationToken)
    {
        // Simple filtering logic
        System.Linq.Expressions.Expression<Func<Ticket, bool>>? filter = null;

        if (request.UserId.HasValue && !request.IsAgent)
        {
            // Customers see their own tickets
            filter = t => t.CreatorId == request.UserId.Value;
        }
        else if (request.IsAgent)
        {
            // Agents see all tickets (or assigned ones, but for now let's say all)
            // Implementation can vary based on requirements.
            // If UserId provided as agent, maybe filtered by assigned?
            // For now, let's keep it simple: Agent sees all.
             filter = null;
        }

        var tickets = await _ticketRepository.GetAllAsync(); // TODO: Add filtering to Repository interface if not exists or use GetAllAsync().Where() in memory (bad for prod)
        
        // Checking IRepository interface capabilities in a moment.
        // Assuming FindAsync exists as seen in Register/Login handlers.
        
        IEnumerable<TicketDTO> ticketDtos;

        if (filter != null)
        {
             var filteredTickets = await _ticketRepository.FindAsync(filter);
             ticketDtos = filteredTickets.Select(t => TicketDTO.FromEntity(t));
        }
        else
        {
             var allTickets = await _ticketRepository.GetAllAsync();
             ticketDtos = allTickets.Select(t => TicketDTO.FromEntity(t));
        }

        return ticketDtos;
    }
}
