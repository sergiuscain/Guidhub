using Guidhub.Modules.Payments.Application.Common;
using Guidhub.Modules.Payments.Domain.Payments;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Payments.Application.Payments.Commands.MarkPaymentAsRefunded;

public sealed class MarkPaymentAsRefundedHandler : IRequestHandler<MarkPaymentAsRefundedCommand, Unit>
{
    private readonly IPaymentsDbContext _db;

    public MarkPaymentAsRefundedHandler(IPaymentsDbContext db)
    {
        _db = db;
    }

    public async Task<Unit> Handle(MarkPaymentAsRefundedCommand request, CancellationToken ct)
    {
        Payment? payment = await _db.Payments.FirstOrDefaultAsync(p => p.Id == request.PaymentId, ct);

        if (payment == null)
            throw new InvalidOperationException("Payment not found.");

        if (payment.Status == PaymentStatus.Refunded)
            return Unit.Value;

        // Клиент может ставить возврат только если он в статусе Confirmed или Paid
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

        // TODO: Публикация PaymentRefundedEvent,
        // Сообщить пользователю о возврате платежа

        return Unit.Value;
    }
}
