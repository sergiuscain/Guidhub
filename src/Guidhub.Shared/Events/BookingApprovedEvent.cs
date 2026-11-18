using Guidhub.Shared.Primitives;

namespace Guidhub.Shared.Events;

public sealed record BookingApprovedEvent(
    Guid BookingId,
    Guid SlotId,
    Guid EventId,
    Guid GuideId,
    Guid ClientUserId,
    int AdultsCount,
    int ChildrenCount,
    decimal AmountToPay
) : IEvent;
