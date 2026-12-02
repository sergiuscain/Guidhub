using Guidhub.Modules.Payments.Application.Common;
using Guidhub.Modules.Payments.Domain.Payments;
using Guidhub.Shared.Contracts.Payments;
using Guidhub.Shared.Events;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Payments.Application.Payments.Commands.CancelPaymentByBooking;

public sealed class CancelPaymentByBookingHandler
    : IRequestHandler<CancelPaymentByBookingCommand, Unit>
{
    private readonly IPaymentsDbContext _db;
    private readonly IPublisher _publisher;

    public CancelPaymentByBookingHandler(IPaymentsDbContext db, IPublisher publisher)
    {
        _db = db;
        _publisher = publisher;
    }

    public async Task<Unit> Handle(CancelPaymentByBookingCommand request, CancellationToken ct)
    {
        Payment? payment = await _db.Payments
            .FirstOrDefaultAsync(p => p.BookingId == request.BookingId, ct);

        // Payment нет — нечего отменять
        if (payment is null)
            return Unit.Value;

        // Неоплаченный — отменяем
        if (payment.Status == PaymentStatus.PendingPayment)
        {
            payment.Status = PaymentStatus.Cancelled;
            payment.IsCancelled = true;
            payment.CancelledAt = DateTime.UtcNow;
            payment.UpdatedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync(ct);
            return Unit.Value;
        }

        // Оплаченный/подтверждённый — статус не меняем, но требуем возврат от гида
        if (payment.Status == PaymentStatus.Paid || payment.Status == PaymentStatus.Confirmed)
        {
            await _publisher.Publish(new PaymentRefundRequiredEvent(
                payment.Id,
                payment.BookingId,
                payment.Amount
            ), ct);

            return Unit.Value;
        }

        // PaidLocally / Cancelled / Refunded — ничего не делаем
        return Unit.Value;
    }
}
