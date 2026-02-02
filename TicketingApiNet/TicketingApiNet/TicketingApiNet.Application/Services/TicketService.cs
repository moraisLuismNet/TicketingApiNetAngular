using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using TicketingApiNet.Application.DTOs.Ticket;
using TicketingApiNet.Application.Interfaces;
using TicketingApiNet.Domain.Entities;
using TicketingApiNet.Domain.Interfaces;
using Microsoft.Extensions.Logging;
using System.Linq;

namespace TicketingApiNet.Application.Services
{
    public class TicketService : ITicketService
    {
        private readonly ITicketRepository _ticketRepository;
        private readonly IEmailService _emailService;
        private readonly IRepository<User> _userRepository;
        private readonly IRepository<Notification> _notificationRepository;
        private readonly IRepository<TicketAttachment> _attachmentRepository;
        private readonly IStorageService _storageService;
        private readonly ILogger<TicketService> _logger;

        public TicketService(
            ITicketRepository ticketRepository, 
            IEmailService emailService, 
            IRepository<User> userRepository,
            IRepository<Notification> notificationRepository,
            IRepository<TicketAttachment> attachmentRepository,
            IStorageService storageService,
            ILogger<TicketService> logger)
        {
            _ticketRepository = ticketRepository;
            _emailService = emailService;
            _userRepository = userRepository;
            _notificationRepository = notificationRepository;
            _attachmentRepository = attachmentRepository;
            _storageService = storageService;
            _logger = logger;
        }

        public async Task<TicketDTO> CreateTicketAsync(CreateTicketDTO createTicketDTO, int userId)
        {
            var ticket = createTicketDTO.ToEntity(userId);

            await _ticketRepository.AddAsync(ticket);

            // Send notification to customer
            var user = await _userRepository.GetByIdAsync(userId);
            if (user != null)
            {
                var subject = "Ticket Created";
                var message = $"Your ticket '{ticket.Title}' has been created successfully. Ticket ID: {ticket.Id}";
                
                // Save to Notifications table
                var notification = new Notification
                {
                    UserId = userId,
                    Title = subject,
                    Message = message,
                    IsRead = false,
                    Status = "Pending"
                };
                await _notificationRepository.AddAsync(notification);
                
                var result = await _emailService.SendEmailAsync(user.Email, subject, message);
                
                // Update notification with result
                notification.Status = result.Success ? "Sent" : "Failed";
                notification.ErrorMessage = result.ErrorMessage;
                await _notificationRepository.UpdateAsync(notification);
            }

            // Send notification to active agents
            var activeAgents = await _userRepository.FindAsync(u => u.Role == TicketingApiNet.Domain.Enums.UserRole.Agent && u.IsActive);
            foreach (var agent in activeAgents)
            {
                var subject = "New Ticket Created";
                var message = $"A new ticket '{ticket.Title}' has been created and is awaiting assignment. Ticket ID: {ticket.Id}";
                
                // Save to Notifications table
                var notification = new Notification
                {
                    UserId = agent.Id,
                    Title = subject,
                    Message = message,
                    IsRead = false,
                    Status = "Pending"
                };
                await _notificationRepository.AddAsync(notification);

                var result = await _emailService.SendEmailAsync(agent.Email, subject, message);

                // Update notification with result
                notification.Status = result.Success ? "Sent" : "Failed";
                notification.ErrorMessage = result.ErrorMessage;
                await _notificationRepository.UpdateAsync(notification);
            }

            // Re-fetch to include navigation properties
            var createdTicket = await _ticketRepository.GetByIdAsync(ticket.Id);
            return TicketDTO.FromEntity(createdTicket!);
        }

        public async Task<TicketDTO> UpdateTicketAsync(int id, UpdateTicketDTO updateTicketDTO)
        {
            var ticket = await _ticketRepository.GetByIdAsync(id);
            if (ticket == null) throw new Exception("Ticket not found");

            var oldStatus = ticket.Status;
            
            updateTicketDTO.UpdateEntity(ticket);
            await _ticketRepository.UpdateAsync(ticket);
            
            // Notify customer if ticket is closed
            await NotifyTicketClosedAsync(ticket, oldStatus);

            // Re-fetch to include navigation properties
            var updatedTicket = await _ticketRepository.GetByIdAsync(ticket.Id);
            return TicketDTO.FromEntity(updatedTicket!);
        }

        public async Task<TicketDTO?> UpdateStatusAsync(int id, TicketingApiNet.Domain.Enums.TicketStatus status)
        {
            var ticket = await _ticketRepository.GetByIdAsync(id);
            if (ticket == null) return null;

            var oldStatus = ticket.Status;

            ticket.Status = status;
            await _ticketRepository.UpdateAsync(ticket);

            await NotifyTicketClosedAsync(ticket, oldStatus);

            var updatedTicket = await _ticketRepository.GetByIdAsync(ticket.Id);
            return TicketDTO.FromEntity(updatedTicket!);
        }

        private async Task NotifyTicketClosedAsync(Ticket ticket, TicketingApiNet.Domain.Enums.TicketStatus oldStatus)
        {
            if (ticket.Status == TicketingApiNet.Domain.Enums.TicketStatus.Closed && oldStatus != TicketingApiNet.Domain.Enums.TicketStatus.Closed)
            {
                var customer = await _userRepository.GetByIdAsync(ticket.CreatorId);
                if (customer != null)
                {
                    var subject = "Ticket Closed";
                    var message = $"Your ticket '{ticket.Title}' (ID: {ticket.Id}) has been marked as Closed.";

                    // Save to Notifications table
                    var notification = new Notification
                    {
                        UserId = customer.Id,
                        Title = subject,
                        Message = message,
                        IsRead = false,
                        Status = "Pending"
                    };
                    await _notificationRepository.AddAsync(notification);

                    var result = await _emailService.SendEmailAsync(customer.Email, subject, message);

                    // Update notification with result
                    notification.Status = result.Success ? "Sent" : "Failed";
                    notification.ErrorMessage = result.ErrorMessage;
                    await _notificationRepository.UpdateAsync(notification);
                }
            }
        }

        public async Task<TicketDTO?> GetTicketByIdAsync(int id)
        {
             var ticket = await _ticketRepository.GetByIdAsync(id);
             return TicketDTO.FromEntity(ticket!);
        }

        public async Task<IEnumerable<TicketDTO>> GetAllTicketsAsync()
        {
            var tickets = await _ticketRepository.GetAllAsync();
            return tickets.Select(t => TicketDTO.FromEntity(t));
        }

        public async Task<IEnumerable<TicketDTO>> GetMyTicketsAsync(int userId)
        {
            var tickets = await _ticketRepository.GetTicketsByUserAsync(userId);
            return tickets.Select(t => TicketDTO.FromEntity(t));
        }

        public async Task<TicketAttachmentDTO> AddAttachmentAsync(int ticketId, int userId, string fileName, string contentType, long size, System.IO.Stream stream)
        {
            var ticket = await _ticketRepository.GetByIdAsync(ticketId);
            if (ticket == null) throw new Exception("Ticket not found");

            var filePath = await _storageService.UploadFileAsync(stream, fileName);

            var attachment = new TicketAttachment
            {
                TicketId = ticketId,
                UploaderId = userId,
                FileName = fileName,
                FilePath = filePath,
                ContentType = contentType,
                Size = size
            };

            await _attachmentRepository.AddAsync(attachment);

            // Re-fetch to include uploader
            var createdAttachment = await _attachmentRepository.GetByIdAsync(attachment.Id);
            return TicketAttachmentDTO.FromEntity(createdAttachment!);
        }
    }
}
