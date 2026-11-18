using Guidhub.Shared.Primitives;

namespace Guidhub.Modules.Payments.Domain.Payments;

public sealed class Payment : Entity
{
    public Guid BookingId { get; set; }
    public decimal Amount { get; set; }
    public string Currency { get; set; } = "RUB";
    public PaymentStatus Status { get; set; } = PaymentStatus.PendingPayment;

    public DateTime? ClientMarkedPaidAt { get; set; }
    public DateTime? GuideConfirmedAt { get; set; }
    public Guid? ConfirmedByUserId { get; set; }

    public bool IsCancelled { get; set; }
    public DateTime? CancelledAt { get; set; }

    public DateTime? RefundedAt { get; set; }
    public RefundedMarkedBy? RefundedMarkedBy { get; set; }
}
