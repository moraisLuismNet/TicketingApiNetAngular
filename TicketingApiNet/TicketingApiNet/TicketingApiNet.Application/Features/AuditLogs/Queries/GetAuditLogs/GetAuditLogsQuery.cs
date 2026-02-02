using MediatR;
using System.Collections.Generic;
using TicketingApiNet.Application.DTOs;

namespace TicketingApiNet.Application.Features.AuditLogs.Queries.GetAuditLogs
{
    public class GetAuditLogsQuery : IRequest<IEnumerable<AuditLogDTO>>
    {
        public int UserId { get; set; }
    }
}
