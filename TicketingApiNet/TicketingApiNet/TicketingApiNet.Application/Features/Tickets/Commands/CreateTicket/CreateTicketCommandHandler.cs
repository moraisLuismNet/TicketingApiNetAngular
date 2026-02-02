using MediatR;
using TicketingApiNet.Application.DTOs.Ticket;
using TicketingApiNet.Application.Interfaces;
using TicketingApiNet.Domain.Entities;
using TicketingApiNet.Domain.Interfaces;

namespace TicketingApiNet.Application.Features.Tickets.Commands.CreateTicket;

public class CreateTicketCommandHandler : IRequestHandler<CreateTicketCommand, TicketDTO>
{
    private readonly ITicketService _ticketService;

    public CreateTicketCommandHandler(ITicketService ticketService)
    {
        _ticketService = ticketService;
    }

    public async Task<TicketDTO> Handle(CreateTicketCommand request, CancellationToken cancellationToken)
    {
        return await _ticketService.CreateTicketAsync(request.Ticket, request.CreatorId);
    }
}
