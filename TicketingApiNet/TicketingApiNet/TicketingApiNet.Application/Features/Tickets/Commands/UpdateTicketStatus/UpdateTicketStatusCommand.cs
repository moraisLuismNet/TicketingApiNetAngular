using MediatR;
using TicketingApiNet.Application.DTOs.Ticket;

namespace TicketingApiNet.Application.Features.Tickets.Commands.UpdateTicketStatus;

public record UpdateTicketStatusCommand(int Id, UpdateTicketStatusDTO UpdateDto) : IRequest<TicketDTO?>;
