using Guidhub.Modules.Payments.Application.Common;
using Guidhub.Modules.Payments.Domain.Payments;
using Guidhub.Shared.Contracts.Payments;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Payments.Application.Payments.Commands.CancelPaymentByBooking;

public sealed class CancelPaymentByBookingHandler
    : IRequestHandler<CancelPaymentByBookingCommand, Unit>
{
    private readonly IPaymentsDbContext _db;

    public CancelPaymentByBookingHandler(IPaymentsDbContext db)
    {
        _db = db;
    }

    public async Task<Unit> Handle(CancelPaymentByBookingCommand request, CancellationToken ct)
    {
        Payment? payment = await _db.Payments
            .FirstOrDefaultAsync(p => p.BookingId == request.BookingId, ct);

        // Payment нет — нечего отменять (тихо пропускаем)
        if (payment is null)
            return Unit.Value;

        // Отменяем только неоплаченные. Paid/Confirmed/Refunded/PaidLocally — не трогаем
        // (деньги уже прошли или оплата на месте — возврат/отмена вручную, отдельный сценарий).
        if (payment.Status != PaymentStatus.PendingPayment)
            return Unit.Value;

        payment.Status = PaymentStatus.Cancelled;
        payment.IsCancelled = true;
        payment.CancelledAt = DateTime.UtcNow;
        payment.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(ct);

        return Unit.Value;
    }
}
