using System.ComponentModel.DataAnnotations;
using TicketingApiNet.Domain.Enums;

namespace TicketingApiNet.Application.DTOs.Ticket;

public class CreateTicketDTO
{
    [Required]
    [StringLength(100, MinimumLength = 5)]
    public string Title { get; set; } = string.Empty;

    [Required]
    [MinLength(10)]
    public string Description { get; set; } = string.Empty;

    [Required]
    [EnumDataType(typeof(TicketPriority))]
    public TicketPriority Priority { get; set; }

    public TicketingApiNet.Domain.Entities.Ticket ToEntity(int creatorId)
    {
        return new TicketingApiNet.Domain.Entities.Ticket
        {
            Title = Title,
            Description = Description,
            Priority = Priority,
            CreatorId = creatorId,
            Status = Domain.Enums.TicketStatus.Open
        };
    }
}
