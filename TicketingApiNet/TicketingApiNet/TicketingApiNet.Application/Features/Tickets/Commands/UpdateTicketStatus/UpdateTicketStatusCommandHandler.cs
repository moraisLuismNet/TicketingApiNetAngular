using MediatR;
using TicketingApiNet.Application.DTOs.Ticket;
using TicketingApiNet.Domain.Entities;
using TicketingApiNet.Domain.Interfaces;
using TicketingApiNet.Application.Interfaces;
using TicketingApiNet.Domain.Enums;

namespace TicketingApiNet.Application.Features.Tickets.Commands.UpdateTicketStatus;

public class UpdateTicketStatusCommandHandler : IRequestHandler<UpdateTicketStatusCommand, TicketDTO?>
{
    private readonly ITicketService _ticketService;

    public UpdateTicketStatusCommandHandler(ITicketService ticketService)
    {
        _ticketService = ticketService;
    }

    public async Task<TicketDTO?> Handle(UpdateTicketStatusCommand request, CancellationToken cancellationToken)
    {
        return await _ticketService.UpdateStatusAsync(request.Id, request.UpdateDto.Status);
    }
}
