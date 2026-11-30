using Guidhub.Shared.Primitives;

namespace Guidhub.Shared.Events;

public sealed record SlotCancelledEvent(
    Guid SlotId,
    Guid EventId,
    Guid GuideId
) : IEvent;
