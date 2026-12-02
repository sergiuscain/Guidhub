namespace Guidhub.Modules.Payments.Domain.Payments;

public enum PaymentStatus
{
    PendingPayment,
    Paid,
    Confirmed,
    PaidLocally,
    Cancelled,
    Refunded
}

public enum RefundedMarkedBy
{
    Client,
    Guide,
    Moderator,
    Admin
}
