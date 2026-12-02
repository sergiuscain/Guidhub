using Guidhub.Modules.Payments.Application.Common;
using Guidhub.Modules.Payments.Domain.Payments;
using Guidhub.Shared.Contracts.Bookings;
using Guidhub.Shared.Events;
using Guidhub.Shared.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Payments.Application.Payments.Commands.ConfirmPayment;

public sealed class ConfirmPaymentHandler : IRequestHandler<ConfirmPaymentCommand, Unit>
{
    private readonly IPaymentsDbContext _db;
    private readonly IPublisher _publisher;
    private readonly IMediator _mediator;

    public ConfirmPaymentHandler(IPaymentsDbContext db, IPublisher publisher, IMediator mediator)
    {
        _db = db;
        _publisher = publisher;
        _mediator = mediator;
    }

    public async Task<Unit> Handle(ConfirmPaymentCommand request, CancellationToken ct)
    {
        Payment? payment = await _db.Payments
            .FirstOrDefaultAsync(p => p.Id == request.PaymentId, ct);

        if (payment == null)
            throw new KeyNotFoundException("Payment not found.");

        if (payment.Status == PaymentStatus.Confirmed)
            return Unit.Value;

        if (payment.Status != PaymentStatus.Paid && payment.Status != PaymentStatus.PendingPayment)
            throw new InvalidOperationException("Payment cannot be confirmed in current status.");

        // Проверка владения: гид должен быть владельцем брони, к которой привязан платёж
        BookingParticipantsDto participants = await _mediator.Send(
            new GetBookingParticipantsQuery(payment.BookingId), ct);

        if (participants.GuideId != request.GuideId)
            throw new ForbiddenException("You do not own this payment.");

        payment.Status = PaymentStatus.Confirmed;
        payment.GuideConfirmedAt = DateTime.UtcNow;
        payment.ConfirmedByUserId = request.GuideId;
        payment.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(ct);

        await _publisher.Publish(new PaymentConfirmedEvent(
            payment.Id,
            payment.BookingId
        ), ct);

        // TODO: обработчик PaymentConfirmedEvent — уведомить клиента (участники через GetBookingParticipantsQuery).
        return Unit.Value;
    }
}
