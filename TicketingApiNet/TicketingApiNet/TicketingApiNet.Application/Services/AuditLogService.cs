using TicketingApiNet.Application.DTOs.Common;
using TicketingApiNet.Application.Interfaces;
using TicketingApiNet.Domain.Entities;
using TicketingApiNet.Domain.Interfaces;

namespace TicketingApiNet.Application.Services;

public class AuditLogService : IAuditLogService
{
    private readonly IAuditLogRepository _auditLogRepository;

    public AuditLogService(IAuditLogRepository auditLogRepository)
    {
        _auditLogRepository = auditLogRepository;
    }

    public async Task<IEnumerable<AuditLogDTO>> GetAllLogsAsync()
    {
        var logs = await _auditLogRepository.GetAllAsync();
        return logs.Select(l => AuditLogDTO.FromEntity(l));
    }

    public async Task<IEnumerable<AuditLogDTO>> GetLogsByEntityAsync(string entityName, int recordId)
    {
        var logs = await _auditLogRepository.FindAsync(l => l.EntityName == entityName && l.RecordId == recordId);
        return logs.Select(l => AuditLogDTO.FromEntity(l));
    }

    public async Task CreateLogAsync(AuditLogDTO logDto)
    {
        var log = new AuditLog
        {
            EntityName = logDto.EntityName,
            Action = logDto.Action,
            RecordId = logDto.RecordId,
            OldValues = logDto.OldValues,
            NewValues = logDto.NewValues,
            UserId = logDto.UserId,
            CreatedAt = DateTime.UtcNow
        };

        await _auditLogRepository.AddAsync(log);
    }
}
