using System.Security.Claims;
using Microsoft.AspNetCore.Mvc;
using TicketingApiNet.Domain.Enums;

namespace TicketingApiNet.Api.Controllers;

[ApiController]
public abstract class BaseApiController : ControllerBase
{
    private static readonly string _agentRole = UserRole.Agent.ToString();
    private static readonly string _adminRole = UserRole.Admin.ToString();

    protected int CurrentUserId => int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)?.Value ?? "0");

    protected string? UserRoleName => User.FindFirst(ClaimTypes.Role)?.Value;

    protected bool IsAgent => UserRoleName == _agentRole || UserRoleName == _adminRole;
    
    protected bool IsAdmin => UserRoleName == _adminRole;
}
