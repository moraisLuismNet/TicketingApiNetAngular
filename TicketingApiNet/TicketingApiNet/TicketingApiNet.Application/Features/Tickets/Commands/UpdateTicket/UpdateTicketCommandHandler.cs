using MediatR;
using TicketingApiNet.Application.DTOs.Ticket;
using TicketingApiNet.Domain.Entities;
using TicketingApiNet.Domain.Interfaces;
using TicketingApiNet.Application.Interfaces;

namespace TicketingApiNet.Application.Features.Tickets.Commands.UpdateTicket;

public class UpdateTicketCommandHandler : IRequestHandler<UpdateTicketCommand, TicketDTO?>
{
    private readonly ITicketService _ticketService;

    public UpdateTicketCommandHandler(ITicketService ticketService)
    {
        _ticketService = ticketService;
    }

    public async Task<TicketDTO?> Handle(UpdateTicketCommand request, CancellationToken cancellationToken)
    {
        return await _ticketService.UpdateTicketAsync(request.Id, request.UpdateDto);
    }
}
