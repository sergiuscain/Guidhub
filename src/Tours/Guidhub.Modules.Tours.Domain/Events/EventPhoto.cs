using Guidhub.Shared.Primitives;

namespace Guidhub.Modules.Tours.Domain.Events;

public sealed class EventPhoto : Entity
{
    public Guid EventId { get; set; }
    public string Url { get; set; } = default!;
    public int SortOrder { get; set; }
}
