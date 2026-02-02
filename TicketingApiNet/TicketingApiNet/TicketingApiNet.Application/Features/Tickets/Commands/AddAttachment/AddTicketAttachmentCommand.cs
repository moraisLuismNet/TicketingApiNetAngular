using MediatR;
using TicketingApiNet.Application.DTOs.Ticket;

namespace TicketingApiNet.Application.Features.Tickets.Commands.AddAttachment;

public record AddTicketAttachmentCommand(
    int TicketId,
    int UserId,
    string FileName,
    string ContentType,
    long Size,
    Stream Stream) : IRequest<TicketAttachmentDTO?>;
