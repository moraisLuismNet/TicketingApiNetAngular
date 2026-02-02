using MediatR;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using TicketingApiNet.Application.DTOs;
using TicketingApiNet.Domain.Interfaces;

namespace TicketingApiNet.Application.Features.AuditLogs.Queries.GetAuditLogs
{
    public class GetAuditLogsQueryHandler : IRequestHandler<GetAuditLogsQuery, IEnumerable<AuditLogDTO>>
    {
        private readonly IAuditLogRepository _auditLogRepository;

        public GetAuditLogsQueryHandler(IAuditLogRepository auditLogRepository)
        {
            _auditLogRepository = auditLogRepository;
        }

        public async Task<IEnumerable<AuditLogDTO>> Handle(GetAuditLogsQuery request, CancellationToken cancellationToken)
        {
            var auditLogs = await _auditLogRepository.GetAllWithUsersAsync();
            
            return auditLogs.Select(log => new AuditLogDTO
            {
                Id = log.Id,
                EntityName = log.EntityName,
                Action = log.Action,
                RecordId = log.RecordId,
                OldValues = log.OldValues,
                NewValues = log.NewValues,
                UserId = log.UserId,
                UserName = log.User?.Username ?? "Unknown",
                CreatedAt = log.CreatedAt
            });
        }
    }
}
