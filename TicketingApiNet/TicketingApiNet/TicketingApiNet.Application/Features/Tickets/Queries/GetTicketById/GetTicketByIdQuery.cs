using MediatR;
using TicketingApiNet.Application.DTOs.Ticket;

namespace TicketingApiNet.Application.Features.Tickets.Queries.GetTicketById;

public record GetTicketByIdQuery(int Id) : IRequest<TicketDTO?>;
