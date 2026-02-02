using System;
using TicketingApiNet.Domain.Common;

namespace TicketingApiNet.Domain.Entities
{
    public class Notification : BaseEntity
    {
        public int UserId { get; set; }
        public User? User { get; set; }
        
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public bool IsRead { get; set; }
        public DateTime? ReadAt { get; set; }
        
        public string Status { get; set; } = "Pending"; // Pending, Sent, Failed
        public string? ErrorMessage { get; set; }
    }
}
