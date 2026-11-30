using Guidhub.Modules.Bookings.Application.Common;
using Guidhub.Modules.Bookings.Domain.Bookings;
using Guidhub.Shared.Events;
using Guidhub.Shared.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Bookings.Application.Bookings.Commands.CancelBooking;

public sealed class CancelBookingHandler : IRequestHandler<CancelBookingCommand, Unit>
{
    private readonly IBookingsDbContext _db;
    private readonly IPublisher _publisher;

    public CancelBookingHandler(IBookingsDbContext db, IPublisher publisher)
    {
        _db = db;
        _publisher = publisher;
    }

    public async Task<Unit> Handle(CancelBookingCommand request, CancellationToken ct)
    {
        // 1. Бронь существует?
        Booking? booking = await _db.Bookings
            .FirstOrDefaultAsync(b => b.Id == request.BookingId, ct);

        if (booking is null)
            throw new KeyNotFoundException("Booking not found.");

        // 2. Кто отменяет: гид (владелец) или клиент?
        bool isGuide = booking.GuideId == request.UserId;
        bool isClient = booking.ClientUserId == request.UserId;

        if (!isGuide && !isClient)
            throw new ForbiddenException("You do not have permission to cancel this booking.");

        // 3. Уже отменена?
        if (booking.IsCancelled)
            throw new KeyNotFoundException("Booking not found or already cancelled.");

        // 4. Клиент (не гид) может отменить только в Requested
        if (isClient && !isGuide && booking.Status != BookingStatus.Requested)
            throw new InvalidOperationException("You can only cancel a booking while it is in Requested status.");

        bool wasApproved = booking.Status == BookingStatus.Approved;

        booking.IsCancelled = true;
        booking.CancelledAt = DateTime.UtcNow;
        booking.CancelledBy = isGuide ? CancelledBy.Guide : CancelledBy.Client;
        booking.Status = BookingStatus.Cancelled;
        booking.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(ct);

        await _publisher.Publish(new BookingCancelledEvent(
            booking.Id,
            booking.SlotId,
            wasApproved,
            booking.AdultsCount,
            booking.ChildrenCount
        ), ct);

        // TODO (следующий сценарий): обработка BookingCancelledEvent — вернуть места в слот,
        // отменить платежи, уведомить стороны.
        return Unit.Value;
    }
}
