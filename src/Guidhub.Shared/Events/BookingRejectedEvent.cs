using Guidhub.Shared.Primitives;

namespace Guidhub.Shared.Events;

public sealed record BookingRejectedEvent(
    Guid BookingId,
    Guid SlotId,
    Guid EventId,
    Guid GuideId,
    Guid ClientUserId,
    string Reason
) : IEvent;
