using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using TicketingApiNet.Application.DTOs;
using TicketingApiNet.Application.Features.AuditLogs.Queries.GetAuditLogs;

namespace TicketingApiNet.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")] // Usually only admins see audit logs
    public class AuditLogsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AuditLogsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<AuditLogDTO>>> GetAuditLogs()
        {
            var query = new GetAuditLogsQuery();
            var auditLogs = await _mediator.Send(query);
            return Ok(auditLogs);
        }
    }
}
