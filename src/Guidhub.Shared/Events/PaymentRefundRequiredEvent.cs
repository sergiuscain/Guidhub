using Guidhub.Shared.Primitives;

namespace Guidhub.Shared.Events;

public sealed record PaymentRefundRequiredEvent(
    Guid PaymentId,
    Guid BookingId,
    decimal Amount
) : IEvent;
