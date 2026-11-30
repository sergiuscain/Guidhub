using Guidhub.Shared.Primitives;

namespace Guidhub.Shared.Events;

public sealed record PaymentRefundedEvent(
    Guid PaymentId,
    Guid BookingId,
    string MarkedBy
) : IEvent;
