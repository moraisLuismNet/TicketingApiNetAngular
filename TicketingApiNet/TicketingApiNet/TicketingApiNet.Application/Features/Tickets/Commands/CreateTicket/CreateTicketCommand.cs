using MediatR;
using TicketingApiNet.Application.DTOs.Ticket;

namespace TicketingApiNet.Application.Features.Tickets.Commands.CreateTicket;

public class CreateTicketCommand : IRequest<TicketDTO>
{
    public CreateTicketDTO Ticket { get; set; }
    public int CreatorId { get; set; }

    public CreateTicketCommand(CreateTicketDTO ticket, int creatorId)
    {
        Ticket = ticket;
        CreatorId = creatorId;
    }
}
