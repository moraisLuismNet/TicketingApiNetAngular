using System.ComponentModel.DataAnnotations;
using TicketingApiNet.Domain.Enums;

namespace TicketingApiNet.Application.DTOs.Ticket;

public class UpdateTicketDTO
{
    public string? Title { get; set; }
    public string? Description { get; set; }

    public TicketStatus? Status { get; set; }

    public TicketPriority? Priority { get; set; }

    public int? AssignedAgentId { get; set; }

    public void UpdateEntity(TicketingApiNet.Domain.Entities.Ticket ticket)
    {
        if (ticket == null) return;
        if (!string.IsNullOrEmpty(Title)) ticket.Title = Title;
        if (!string.IsNullOrEmpty(Description)) ticket.Description = Description;
        if (Status.HasValue) ticket.Status = Status.Value;
        if (Priority.HasValue) ticket.Priority = Priority.Value;
        if (AssignedAgentId.HasValue) ticket.AssignedAgentId = AssignedAgentId.Value;
    }
}


