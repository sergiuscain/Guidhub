using Guidhub.Modules.Payments.Application.Common;
using Guidhub.Modules.Payments.Domain.Payments;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Payments.Application.Payments.Commands.MarkPaymentAsPaid;

public sealed class MarkPaymentAsPaidHandler : IRequestHandler<MarkPaymentAsPaidCommand, Unit>
{
    private readonly IPaymentsDbContext _db;

    public MarkPaymentAsPaidHandler(IPaymentsDbContext db)
    {
        _db = db;
    }

    public async Task<Unit> Handle(MarkPaymentAsPaidCommand request, CancellationToken ct)
    {
        Payment? payment = await _db.Payments.FirstOrDefaultAsync(p => p.Id == request.PaymentId, ct);

        if (payment == null)
            throw new InvalidOperationException("Payment not found.");

        if (payment.Status == PaymentStatus.Paid)
            return Unit.Value; // Уже оплачен

        if (payment.Status != PaymentStatus.PendingPayment && payment.Status != PaymentStatus.Refunded)
            throw new InvalidOperationException("Only pending or refunded payments can be marked as paid.");

        payment.Status = PaymentStatus.Paid;
        payment.ClientMarkedPaidAt = DateTime.UtcNow;
        payment.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(ct);

        // TODO: Публикация события PaymentMarkedPaid (для уведомлений гиду)
        // Сообщить гиду, что платеж был помечен как оплаченный клиентом
        // И ожидает подтверждения получения платежа от гида.

        return Unit.Value;
    }
}
