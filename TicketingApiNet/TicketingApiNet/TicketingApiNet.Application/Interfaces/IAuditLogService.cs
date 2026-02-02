using TicketingApiNet.Application.DTOs.Common;

namespace TicketingApiNet.Application.Interfaces;

public interface IAuditLogService
{
    Task<IEnumerable<AuditLogDTO>> GetAllLogsAsync();
    Task<IEnumerable<AuditLogDTO>> GetLogsByEntityAsync(string entityName, int recordId);
    Task CreateLogAsync(AuditLogDTO logDto);
}
