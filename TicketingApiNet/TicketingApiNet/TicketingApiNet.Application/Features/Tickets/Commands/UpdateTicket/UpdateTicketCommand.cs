using MediatR;
using TicketingApiNet.Application.DTOs.Ticket;

namespace TicketingApiNet.Application.Features.Tickets.Commands.UpdateTicket;

public record UpdateTicketCommand(int Id, UpdateTicketDTO UpdateDto) : IRequest<TicketDTO?>;
