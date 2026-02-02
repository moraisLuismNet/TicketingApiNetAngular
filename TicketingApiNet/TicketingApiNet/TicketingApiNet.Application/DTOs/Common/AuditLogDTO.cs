namespace TicketingApiNet.Application.DTOs.Common;

public class AuditLogDTO
{
    public int Id { get; set; }
    public string EntityName { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
    public int RecordId { get; set; }
    public string OldValues { get; set; } = string.Empty;
    public string NewValues { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public int UserId { get; set; }
    public string UserName { get; set; } = string.Empty;

    public static AuditLogDTO FromEntity(TicketingApiNet.Domain.Entities.AuditLog log)
    {
        if (log == null) return null!;

        return new AuditLogDTO
        {
            Id = log.Id,
            EntityName = log.EntityName,
            Action = log.Action,
            RecordId = log.RecordId,
            OldValues = log.OldValues,
            NewValues = log.NewValues,
            CreatedAt = log.CreatedAt,
            UserId = log.UserId,
            UserName = log.User?.FullName ?? log.User?.Email ?? "System"
        };
    }
}
