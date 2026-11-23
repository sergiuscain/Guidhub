using Guidhub.Modules.Payments.Application.Common;
using Guidhub.Modules.Payments.Domain.Payments;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Payments.Application.Payments.Commands.ConfirmPayment;

public sealed class ConfirmPaymentHandler : IRequestHandler<ConfirmPaymentCommand, Unit>
{
    private readonly IPaymentsDbContext _db;

    public ConfirmPaymentHandler(IPaymentsDbContext db)
    {
        _db = db;
    }

    public async Task<Unit> Handle(ConfirmPaymentCommand request, CancellationToken ct)
    {
        Payment? payment = await _db.Payments.FirstOrDefaultAsync(p => p.Id == request.PaymentId, ct);
        /* TODO: добавить проверку request.GuideId 
           В идеале нужно проверить, что request.GuideId — это действительно тот гид,
           к которому относится BookingId. 
           Для этого нужен MediatR-запрос в Bookings. Добавим это чуть позже (в задачу на безопасность), чтобы сейчас не тормозить.
        */

        if (payment == null)
            throw new InvalidOperationException("Payment not found.");

        if (payment.Status == PaymentStatus.Confirmed)
            return Unit.Value; // Уже подтвержден

        if (payment.Status != PaymentStatus.Paid && payment.Status != PaymentStatus.PendingPayment)
            throw new InvalidOperationException("Payment cannot be confirmed in current status.");

        payment.Status = PaymentStatus.Confirmed;
        payment.GuideConfirmedAt = DateTime.UtcNow;
        payment.ConfirmedByUserId = request.GuideId;
        payment.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(ct);

        // TODO: Публикация PaymentConfirmedEvent (для уведомлений)
        // Сообщить клиенту, что платеж подтвержден, и что гид подтвердил его.

        return Unit.Value;
    }
}
