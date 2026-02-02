using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TicketingApiNet.Application.DTOs.Ticket;
using TicketingApiNet.Application.Features.Tickets.Commands.CreateTicket;
using TicketingApiNet.Application.Features.Tickets.Commands.UpdateTicket;
using TicketingApiNet.Application.Features.Tickets.Commands.UpdateTicketStatus;
using TicketingApiNet.Application.Features.Tickets.Commands.AddAttachment;
using TicketingApiNet.Application.Features.Tickets.Commands.DeleteTicket;
using TicketingApiNet.Application.Features.Tickets.Queries.GetTicketById;
using TicketingApiNet.Application.Features.Tickets.Queries.GetTickets;
using TicketingApiNet.Application.Features.Tickets.Queries.GetTicketAttachment;
using TicketingApiNet.Domain.Enums;

namespace TicketingApiNet.Api.Controllers;

[Route("api/[controller]")]
[Authorize]
public class TicketsController : BaseApiController
{
    private readonly IMediator _mediator;

    public TicketsController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTicketDTO ticketDto)
    {
        var command = new CreateTicketCommand(ticketDto, CurrentUserId);
        var result = await _mediator.Send(command);
        return Ok(result);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var query = new GetTicketsQuery(CurrentUserId, IsAgent);
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var query = new GetTicketByIdQuery(id);
        var result = await _mediator.Send(query);
        
        if (result == null) return NotFound();
        
        return Ok(result);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateTicketDTO updateDto)
    {
        var command = new UpdateTicketCommand(id, updateDto);
        var result = await _mediator.Send(command);
        
        if (result == null) return NotFound();
        
        return Ok(result);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var command = new DeleteTicketCommand(id);
        var result = await _mediator.Send(command);
        
        if (!result) return NotFound();
        
        return NoContent();
    }

    [HttpPatch("{id}/status")]
    public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateTicketStatusDTO updateDto)
    {
        var command = new UpdateTicketStatusCommand(id, updateDto);
        var result = await _mediator.Send(command);
        
        if (result == null) return NotFound();
        
        return Ok(result);
    }


    [HttpPost("{id}/attachments")]
    public async Task<IActionResult> AddAttachment(int id, IFormFile file)
    {
        if (file == null || file.Length == 0) return BadRequest("File is empty");

        var command = new AddTicketAttachmentCommand(
            id,
            CurrentUserId,
            file.FileName,
            file.ContentType,
            file.Length,
            file.OpenReadStream());

        var result = await _mediator.Send(command);
        
        if (result == null) return NotFound();
        
        return Ok(result);
    }

    [HttpGet("{id}/attachments/{attachmentId}")]
    public async Task<IActionResult> GetAttachment(int id, int attachmentId)
    {
        var query = new GetTicketAttachmentQuery(id, attachmentId);
        var result = await _mediator.Send(query);

        if (result == null) return NotFound();

        return File(result.Content, result.ContentType, result.FileName);
    }
}
