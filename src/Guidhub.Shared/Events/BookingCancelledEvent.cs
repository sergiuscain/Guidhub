using Guidhub.Shared.Primitives;

namespace Guidhub.Shared.Events;

public sealed record BookingCancelledEvent(
    Guid BookingId,
    Guid SlotId,
    bool WasApproved,
    int AdultsCount,
    int ChildrenCount
) : IEvent;
