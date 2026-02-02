using System;
using System.Collections.Generic;
using TicketingApiNet.Domain.Common;
using TicketingApiNet.Domain.Enums;

namespace TicketingApiNet.Domain.Entities
{
    public class Ticket : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public TicketPriority Priority { get; set; }
        public TicketStatus Status { get; set; } = TicketStatus.Open;
        
        public int CreatorId { get; set; }
        public User? Creator { get; set; }

        public int? AssignedAgentId { get; set; }
        public User? AssignedAgent { get; set; }

        public ICollection<TicketAttachment> Attachments { get; set; } = new List<TicketAttachment>();
    }
}
