using System.ComponentModel.DataAnnotations;
using TicketingApiNet.Domain.Enums;

namespace TicketingApiNet.Application.DTOs.Ticket;

public class UpdateTicketStatusDTO
{
    [Required]
    public TicketStatus Status { get; set; }

}
