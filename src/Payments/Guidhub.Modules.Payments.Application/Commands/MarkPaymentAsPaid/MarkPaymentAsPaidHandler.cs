using Guidhub.Modules.Payments.Application.Common;
using Guidhub.Modules.Payments.Domain.Payments;
using Guidhub.Shared.Events;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Payments.Application.Payments.Commands.MarkPaymentAsPaid;

public sealed class MarkPaymentAsPaidHandler : IRequestHandler<MarkPaymentAsPaidCommand, Unit>
{
    private readonly IPaymentsDbContext _db;
    private readonly IPublisher _publisher;

    public MarkPaymentAsPaidHandler(IPaymentsDbContext db, IPublisher publisher)
    {
        _db = db;
        _publisher = publisher;
    }

    public async Task<Unit> Handle(MarkPaymentAsPaidCommand request, CancellationToken ct)
    {
        Payment? payment = await _db.Payments
            .FirstOrDefaultAsync(p => p.Id == request.PaymentId, ct);

        if (payment == null)
            throw new KeyNotFoundException("Payment not found.");

        if (payment.Status == PaymentStatus.Paid)
            return Unit.Value;

        if (payment.Status != PaymentStatus.PendingPayment && payment.Status != PaymentStatus.Refunded)
            throw new InvalidOperationException("Only pending or refunded payments can be marked as paid.");

        payment.Status = PaymentStatus.Paid;
        payment.ClientMarkedPaidAt = DateTime.UtcNow;
        payment.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(ct);

        await _publisher.Publish(new PaymentMarkedPaidEvent(
            payment.Id,
            payment.BookingId
        ), ct);

        // TODO: обработчик PaymentMarkedPaidEvent — уведомить гида (участники через GetBookingParticipantsQuery).
        return Unit.Value;
    }
}
