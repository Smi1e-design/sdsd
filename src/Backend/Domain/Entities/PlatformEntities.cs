using Maza.Domain.Common;
using Maza.Domain.Enums;

namespace Maza.Domain.Entities;

public sealed class Notification : AuditableEntity
{
    public Guid UserId { get; set; }
    public NotificationChannel Channel { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public bool IsRead { get; set; }
    public DateTimeOffset? SentAtUtc { get; set; }
}

public sealed class PushToken : AuditableEntity
{
    public Guid UserId { get; set; }
    public string DeviceId { get; set; } = string.Empty;
    public string Token { get; set; } = string.Empty;
    public string Platform { get; set; } = string.Empty;
    public bool IsActive { get; set; }
}

public sealed class Translation : AuditableEntity
{
    public string EntityName { get; set; } = string.Empty;
    public Guid EntityId { get; set; }
    public string FieldName { get; set; } = string.Empty;
    public string LanguageCode { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
}

public sealed class AuditLog : AuditableEntity
{
    public Guid? UserId { get; set; }
    public string EntityName { get; set; } = string.Empty;
    public Guid EntityId { get; set; }
    public string Action { get; set; } = string.Empty;
    public string ChangesJson { get; set; } = string.Empty;
    public string IpAddress { get; set; } = string.Empty;
}

public sealed class ModerationQueue : AuditableEntity
{
    public string EntityName { get; set; } = string.Empty;
    public Guid EntityId { get; set; }
    public string PayloadJson { get; set; } = string.Empty;
    public ModerationStatus Status { get; set; }
    public Guid? AssignedModeratorUserId { get; set; }
    public string? ResolutionNotes { get; set; }
}
