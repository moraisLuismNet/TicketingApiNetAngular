namespace TicketingApiNet.Application.DTOs.Ticket;

public class TicketAttachmentDTO
{
    public int Id { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public string ContentType { get; set; } = string.Empty;
    public long Size { get; set; }
    public int UploaderId { get; set; }

    public static TicketAttachmentDTO FromEntity(TicketingApiNet.Domain.Entities.TicketAttachment attachment)
    {
        if (attachment == null) return null!;

        return new TicketAttachmentDTO
        {
            Id = attachment.Id,
            FileName = attachment.FileName,
            FilePath = attachment.FilePath,
            ContentType = attachment.ContentType,
            Size = attachment.Size,
            UploaderId = attachment.UploaderId
        };
    }
}
