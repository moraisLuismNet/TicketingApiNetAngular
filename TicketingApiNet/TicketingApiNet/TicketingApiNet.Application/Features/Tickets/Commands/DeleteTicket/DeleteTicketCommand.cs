using MediatR;

namespace TicketingApiNet.Application.Features.Tickets.Commands.DeleteTicket;

public record DeleteTicketCommand(int Id) : IRequest<bool>;
