using MediatR;
using Microsoft.Extensions.Logging;
using TicketingApiNet.Application.DTOs.Ticket;
using TicketingApiNet.Application.Interfaces;

namespace TicketingApiNet.Application.Features.Tickets.Commands.AddAttachment;

public class AddTicketAttachmentCommandHandler : IRequestHandler<AddTicketAttachmentCommand, TicketAttachmentDTO?>
{
    private readonly ITicketService _ticketService;
    private readonly ILogger<AddTicketAttachmentCommandHandler> _logger;

    public AddTicketAttachmentCommandHandler(ITicketService ticketService, ILogger<AddTicketAttachmentCommandHandler> logger)
    {
        _ticketService = ticketService;
        _logger = logger;
    }

    public async Task<TicketAttachmentDTO?> Handle(AddTicketAttachmentCommand request, CancellationToken cancellationToken)
    {
        try
        {
            return await _ticketService.AddAttachmentAsync(
                request.TicketId,
                request.UserId,
                request.FileName,
                request.ContentType,
                request.Size,
                request.Stream);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error adding attachment for ticket {TicketId}", request.TicketId);
            return null;
        }
    }
}
