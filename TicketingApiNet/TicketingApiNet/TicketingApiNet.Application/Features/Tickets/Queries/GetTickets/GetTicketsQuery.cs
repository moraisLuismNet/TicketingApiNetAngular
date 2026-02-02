using MediatR;
using TicketingApiNet.Application.DTOs.Ticket;

namespace TicketingApiNet.Application.Features.Tickets.Queries.GetTickets;

public class GetTicketsQuery : IRequest<IEnumerable<TicketDTO>>
{
    public int? UserId { get; set; } // Filter by user if needed (e.g. for customers)
    public bool IsAgent { get; set; } = false;

    public GetTicketsQuery(int? userId = null, bool isAgent = false)
    {
        UserId = userId;
        IsAgent = isAgent;
    }
}
