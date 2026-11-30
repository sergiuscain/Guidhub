using Guidhub.Modules.Payments.Application.Common;
using Guidhub.Modules.Payments.Domain.Payments;
using Guidhub.Shared.Events;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Payments.Application.Payments.Commands.MarkPaymentAsRefunded;

public sealed class MarkPaymentAsRefundedHandler : IRequestHandler<MarkPaymentAsRefundedCommand, Unit>
{
    private readonly IPaymentsDbContext _db;
    private readonly IPublisher _publisher;

    public MarkPaymentAsRefundedHandler(IPaymentsDbContext db, IPublisher publisher)
    {
        _db = db;
        _publisher = publisher;
    }

    public async Task<Unit> Handle(MarkPaymentAsRefundedCommand request, CancellationToken ct)
    {
        Payment? payment = await _db.Payments
            .FirstOrDefaultAsync(p => p.Id == request.PaymentId, ct);

        if (payment == null)
            throw new KeyNotFoundException("Payment not found.");

        if (payment.Status == PaymentStatus.Refunded)
            return Unit.Value;

        if (request.MarkedBy == RefundedMarkedBy.Client &&
            payment.Status != PaymentStatus.Confirmed &&
            payment.Status != PaymentStatus.Paid)
        {
            throw new InvalidOperationException("Can only mark refund for paid or confirmed payments.");
        }

        payment.Status = PaymentStatus.Refunded;
        payment.RefundedAt = DateTime.UtcNow;
        payment.RefundedMarkedBy = request.MarkedBy;
        payment.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(ct);

        await _publisher.Publish(new PaymentRefundedEvent(
            payment.Id,
            payment.BookingId,
            request.MarkedBy.ToString()
        ), ct);

        // TODO: обработчик PaymentRefundedEvent — уведомить пользователя о возврате (участники через GetBookingParticipantsQuery).
        return Unit.Value;
    }
}
