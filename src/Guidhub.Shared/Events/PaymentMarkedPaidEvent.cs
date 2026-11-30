using Guidhub.Shared.Primitives;

namespace Guidhub.Shared.Events;

public sealed record PaymentMarkedPaidEvent(
    Guid PaymentId,
    Guid BookingId,
    Guid GuideId,
    Guid ClientUserId
) : IEvent;
