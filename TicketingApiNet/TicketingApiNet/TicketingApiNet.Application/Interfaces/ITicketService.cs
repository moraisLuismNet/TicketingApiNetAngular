using System.Collections.Generic;
using System.Threading.Tasks;
using TicketingApiNet.Application.DTOs.Ticket;
using TicketingApiNet.Domain.Enums;

namespace TicketingApiNet.Application.Interfaces
{
    public interface ITicketService
    {
        Task<TicketDTO> CreateTicketAsync(CreateTicketDTO createTicketDTO, int userId);
        Task<TicketDTO> UpdateTicketAsync(int id, UpdateTicketDTO updateTicketDTO);
        Task<TicketDTO?> UpdateStatusAsync(int id, TicketStatus status);
        Task<TicketDTO?> GetTicketByIdAsync(int id);
        Task<IEnumerable<TicketDTO>> GetAllTicketsAsync();
        Task<IEnumerable<TicketDTO>> GetMyTicketsAsync(int userId);
        Task<TicketAttachmentDTO> AddAttachmentAsync(int ticketId, int userId, string fileName, string contentType, long size, System.IO.Stream stream);
    }
}
