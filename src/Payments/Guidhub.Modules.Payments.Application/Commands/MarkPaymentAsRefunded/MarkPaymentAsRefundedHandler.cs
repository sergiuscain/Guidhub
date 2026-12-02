using Guidhub.Modules.Payments.Application.Common;
using Guidhub.Modules.Payments.Domain.Payments;
using Guidhub.Shared.Contracts.Bookings;
using Guidhub.Shared.Events;
using Guidhub.Shared.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Payments.Application.Payments.Commands.MarkPaymentAsRefunded;

public sealed class MarkPaymentAsRefundedHandler : IRequestHandler<MarkPaymentAsRefundedCommand, Unit>
{
    private readonly IPaymentsDbContext _db;
    private readonly IPublisher _publisher;
    private readonly IMediator _mediator;

    public MarkPaymentAsRefundedHandler(IPaymentsDbContext db, IPublisher publisher, IMediator mediator)
    {
        _db = db;
        _publisher = publisher;
        _mediator = mediator;
    }

    public async Task<Unit> Handle(MarkPaymentAsRefundedCommand request, CancellationToken ct)
    {
        Payment? payment = await _db.Payments
            .FirstOrDefaultAsync(p => p.Id == request.PaymentId, ct);

        if (payment == null)
            throw new KeyNotFoundException("Payment not found.");

        if (payment.Status == PaymentStatus.Refunded)
            return Unit.Value;

        // Проверка прав: клиент/гид — только своя бронь; Admin/Moderator — без проверки
        if (request.MarkedBy == RefundedMarkedBy.Client || request.MarkedBy == RefundedMarkedBy.Guide)
        {
            BookingParticipantsDto participants = await _mediator.Send(
                new GetBookingParticipantsQuery(payment.BookingId), ct);

            if (request.MarkedBy == RefundedMarkedBy.Client && participants.ClientUserId != request.UserId)
                throw new ForbiddenException("You do not have permission to mark this payment as refunded.");

            if (request.MarkedBy == RefundedMarkedBy.Guide && participants.GuideId != request.UserId)
                throw new ForbiddenException("You do not have permission to mark this payment as refunded.");
        }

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

        return Unit.Value;
    }
}
