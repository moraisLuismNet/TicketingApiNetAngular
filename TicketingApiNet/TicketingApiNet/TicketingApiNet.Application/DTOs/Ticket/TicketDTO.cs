using TicketingApiNet.Domain.Enums;

namespace TicketingApiNet.Application.DTOs.Ticket;

public class TicketDTO
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TicketPriority Priority { get; set; }
    public TicketStatus Status { get; set; }
    public DateTime CreatedAt { get; set; }
    public int CreatorId { get; set; }
    public string CreatorName { get; set; } = string.Empty;
    public string CreatorEmail { get; set; } = string.Empty;
    public int? AssignedAgentId { get; set; }
    public string AssignedAgentName { get; set; } = string.Empty;
    public string AssignedAgentEmail { get; set; } = string.Empty;

    public ICollection<TicketAttachmentDTO> Attachments { get; set; } = new List<TicketAttachmentDTO>();

    public static TicketDTO FromEntity(TicketingApiNet.Domain.Entities.Ticket ticket)
    {
        if (ticket == null) return null!;

        return new TicketDTO
        {
            Id = ticket.Id,
            Title = ticket.Title,
            Description = ticket.Description,
            Priority = ticket.Priority,
            Status = ticket.Status,
            CreatedAt = ticket.CreatedAt,
            CreatorId = ticket.CreatorId,
            CreatorName = ticket.Creator?.FullName ?? ticket.Creator?.Email ?? string.Empty,
            CreatorEmail = ticket.Creator?.Email ?? string.Empty,
            AssignedAgentId = ticket.AssignedAgentId,
            AssignedAgentName = ticket.AssignedAgent?.FullName ?? ticket.AssignedAgent?.Email ?? string.Empty,
            AssignedAgentEmail = ticket.AssignedAgent?.Email ?? string.Empty,
            Attachments = ticket.Attachments?.Select(a => TicketAttachmentDTO.FromEntity(a)).ToList() ?? new List<TicketAttachmentDTO>()
        };
    }
}
