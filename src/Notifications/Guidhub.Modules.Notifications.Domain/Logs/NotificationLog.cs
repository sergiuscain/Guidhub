using Guidhub.Shared.Primitives;

namespace Guidhub.Modules.Notifications.Domain.Logs;

public sealed class NotificationLog : Entity
{
    public Guid UserId { get; set; }
    public string Type { get; set; } = default!;
    public string Payload { get; set; } = default!; // JSON
    public string Channel { get; set; } = "Log"; // В MVP всегда "Log"
    public NotificationStatus Status { get; set; } = NotificationStatus.Pending;
    public DateTime? SentAt { get; set; }
}
