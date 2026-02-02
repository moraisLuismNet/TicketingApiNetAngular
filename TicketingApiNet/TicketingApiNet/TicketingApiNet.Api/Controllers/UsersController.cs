using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using TicketingApiNet.Application.DTOs.User;
using TicketingApiNet.Application.Features.Users.Commands.UpdateUser;
using TicketingApiNet.Application.Features.Users.Queries.GetAllUsers;
using TicketingApiNet.Application.Interfaces;
using TicketingApiNet.Domain.Enums;

namespace TicketingApiNet.Api.Controllers;

[Route("api/[controller]")]
[Authorize]
public class UsersController : BaseApiController
{
    private readonly IMediator _mediator;
    private readonly IUserService _userService;

    public UsersController(IMediator mediator, IUserService userService)
    {
        _mediator = mediator;
        _userService = userService;
    }

    [HttpGet]
    [Authorize(Roles = "Admin,Agent")]
    public async Task<IActionResult> GetAll([FromQuery] int? role)
    {
        var roleEnum = role.HasValue ? (UserRole?)role.Value : null;
        var query = new GetAllUsersQuery(roleEnum);
        var result = await _mediator.Send(query);
        return Ok(result);
    }



    [HttpGet("me")]
    public async Task<IActionResult> GetMe()
    {
        var user = await _userService.GetUserByIdAsync(CurrentUserId);
        
        if (user == null) return NotFound();
        
        return Ok(user);
    }

    [HttpPut("me")]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateUserDTO updateDto)
    {
        var command = new UpdateUserCommand(CurrentUserId, updateDto);
        var result = await _mediator.Send(command);
        
        if (result == null) return NotFound();
        
        return Ok(result);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var user = await _userService.GetUserByIdAsync(id);
        
        if (user == null) return NotFound();
        
        return Ok(user);
    }
}
