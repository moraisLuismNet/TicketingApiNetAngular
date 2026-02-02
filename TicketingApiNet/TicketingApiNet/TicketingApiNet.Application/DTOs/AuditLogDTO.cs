using System;

namespace TicketingApiNet.Application.DTOs
{
    public class AuditLogDTO
    {
        public int Id { get; set; }
        public string EntityName { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
        public int RecordId { get; set; }
        public string OldValues { get; set; } = string.Empty;
        public string NewValues { get; set; } = string.Empty;
        public int UserId { get; set; }
        public string UserName { get; set; } = string.Empty; 
        public DateTime CreatedAt { get; set; }
    }
}
