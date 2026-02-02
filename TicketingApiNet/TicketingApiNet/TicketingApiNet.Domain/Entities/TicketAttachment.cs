using TicketingApiNet.Domain.Common;

namespace TicketingApiNet.Domain.Entities
{
    public class TicketAttachment : BaseEntity
    {
        public string FileName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public long Size { get; set; }

        public int TicketId { get; set; }
        public Ticket? Ticket { get; set; }

        public int UploaderId { get; set; }
        public User? Uploader { get; set; }
    }
}
