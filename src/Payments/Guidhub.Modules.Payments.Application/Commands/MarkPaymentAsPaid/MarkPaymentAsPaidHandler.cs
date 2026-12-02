using Guidhub.Modules.Payments.Application.Common;
using Guidhub.Modules.Payments.Domain.Payments;
using Guidhub.Shared.Contracts.Bookings;
using Guidhub.Shared.Events;
using Guidhub.Shared.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Payments.Application.Payments.Commands.MarkPaymentAsPaid;

public sealed class MarkPaymentAsPaidHandler : IRequestHandler<MarkPaymentAsPaidCommand, Unit>
{
    private readonly IPaymentsDbContext _db;
    private readonly IPublisher _publisher;
    private readonly IMediator _mediator;

    public MarkPaymentAsPaidHandler(IPaymentsDbContext db, IPublisher publisher, IMediator mediator)
    {
        _db = db;
        _publisher = publisher;
        _mediator = mediator;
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

        // Проверка владения: клиент должен быть владельцем брони
        BookingParticipantsDto participants = await _mediator.Send(
            new GetBookingParticipantsQuery(payment.BookingId), ct);

        if (participants.ClientUserId != request.ClientUserId)
            throw new ForbiddenException("You do not own this payment.");

        payment.Status = PaymentStatus.Paid;
        payment.ClientMarkedPaidAt = DateTime.UtcNow;
        payment.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(ct);

        await _publisher.Publish(new PaymentMarkedPaidEvent(
            payment.Id,
            payment.BookingId
        ), ct);

        return Unit.Value;
    }
}
