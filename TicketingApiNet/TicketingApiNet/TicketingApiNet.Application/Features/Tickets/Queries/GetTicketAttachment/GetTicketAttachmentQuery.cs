using MediatR;

namespace TicketingApiNet.Application.Features.Tickets.Queries.GetTicketAttachment;

public record GetTicketAttachmentQuery(int TicketId, int AttachmentId) : IRequest<AttachmentResponse?>;
