using Guidhub.Modules.Bookings.Application.Common;
using Guidhub.Modules.Bookings.Domain.Bookings;
using Guidhub.Shared.Events;
using Guidhub.Shared.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Bookings.Application.Bookings.Commands.RejectBooking;

public sealed class RejectBookingHandler : IRequestHandler<RejectBookingCommand, Unit>
{
    private readonly IBookingsDbContext _db;
    private readonly IPublisher _publisher;

    public RejectBookingHandler(IBookingsDbContext db, IPublisher publisher)
    {
        _db = db;
        _publisher = publisher;
    }

    public async Task<Unit> Handle(RejectBookingCommand request, CancellationToken ct)
    {
        // 1. Валидация причины
        string reason = request.Reason?.Trim() ?? string.Empty;
        if (reason.Length == 0)
            throw new ArgumentException("Reject reason is required.");

        if (reason.Length > 500)
            throw new ArgumentException("Reject reason must not exceed 500 characters.");

        // 2. Бронь существует?
        Booking? booking = await _db.Bookings
            .FirstOrDefaultAsync(b => b.Id == request.BookingId, ct);

        if (booking is null)
            throw new KeyNotFoundException("Booking not found.");

        // 3. Бронь принадлежит этому гиду?
        if (booking.GuideId != request.GuideId)
            throw new ForbiddenException("You do not own this booking.");

        // 4. Статус позволяет отклонить?
        if (booking.Status != BookingStatus.Requested)
            throw new InvalidOperationException("Only bookings in Requested status can be rejected.");

        // 5. Отклонение
        booking.Status = BookingStatus.Rejected;
        booking.RejectReason = reason;
        booking.RejectedAt = DateTime.UtcNow;
        booking.RejectedByUserId = request.GuideId;
        booking.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(ct);

        // 6. Событие — уведомить клиента
        await _publisher.Publish(new BookingRejectedEvent(
            booking.Id,
            booking.SlotId,
            booking.EventId,
            booking.GuideId,
            booking.ClientUserId,
            reason
        ), ct);

        return Unit.Value;
    }
}
