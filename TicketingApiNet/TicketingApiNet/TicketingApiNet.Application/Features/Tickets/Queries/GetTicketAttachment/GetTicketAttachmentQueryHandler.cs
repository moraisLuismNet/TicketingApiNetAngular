using MediatR;
using TicketingApiNet.Domain.Entities;
using TicketingApiNet.Domain.Interfaces;

namespace TicketingApiNet.Application.Features.Tickets.Queries.GetTicketAttachment;

public class GetTicketAttachmentQueryHandler : IRequestHandler<GetTicketAttachmentQuery, AttachmentResponse?>
{
    private readonly IRepository<TicketAttachment> _attachmentRepository;
    private readonly IStorageService _storageService;

    public GetTicketAttachmentQueryHandler(
        IRepository<TicketAttachment> attachmentRepository,
        IStorageService storageService)
    {
        _attachmentRepository = attachmentRepository;
        _storageService = storageService;
    }

    public async Task<AttachmentResponse?> Handle(GetTicketAttachmentQuery request, CancellationToken cancellationToken)
    {
        var attachment = await _attachmentRepository.GetByIdAsync(request.AttachmentId);

        if (attachment == null || attachment.TicketId != request.TicketId)
        {
            return null;
        }

        var stream = await _storageService.GetFileAsync(attachment.FilePath);

        return new AttachmentResponse
        {
            FileName = attachment.FileName,
            ContentType = attachment.ContentType,
            Content = stream
        };
    }
}
