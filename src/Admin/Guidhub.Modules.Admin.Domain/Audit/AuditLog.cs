using Guidhub.Shared.Primitives;

namespace Guidhub.Modules.Admin.Domain.Audit;

public sealed class AuditLog : Entity
{
    public Guid ActorUserId { get; set; }
    public string Action { get; set; } = default!;
    public string EntityType { get; set; } = default!;
    public Guid EntityId { get; set; }
    public string? Payload { get; set; } // JSON
}
