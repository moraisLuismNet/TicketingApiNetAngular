namespace TicketingApiNet.Application.Features.Tickets.Queries.GetTicketAttachment;

public class AttachmentResponse
{
    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public Stream Content { get; set; } = null!;
}
