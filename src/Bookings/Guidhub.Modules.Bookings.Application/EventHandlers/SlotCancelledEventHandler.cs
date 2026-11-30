using Guidhub.Modules.Bookings.Application.Common;
using Guidhub.Modules.Bookings.Domain.Bookings;
using Guidhub.Shared.Events;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Bookings.Application.EventHandlers;

public sealed class SlotCancelledEventHandler : INotificationHandler<SlotCancelledEvent>
{
    private readonly IBookingsDbContext _db;

    public SlotCancelledEventHandler(IBookingsDbContext db)
    {
        _db = db;
    }

    public async Task Handle(SlotCancelledEvent notification, CancellationToken ct)
    {
        List<Booking> activeBookings = await _db.Bookings
            .Where(b => b.SlotId == notification.SlotId
                     && !b.IsCancelled
                     && (b.Status == BookingStatus.Requested || b.Status == BookingStatus.Approved))
            .ToListAsync(ct);

        if (activeBookings.Count == 0)
            return;

        DateTime now = DateTime.UtcNow;
        foreach (Booking booking in activeBookings)
        {
            booking.IsCancelled = true;
            booking.CancelledAt = now;
            booking.CancelledBy = CancelledBy.SlotCancelled;
            booking.Status = BookingStatus.Cancelled;
            booking.UpdatedAt = now;
        }

        await _db.SaveChangesAsync(ct);

        // TODO (следующий сценарий): для каждой отменённой Approved-брони — инициировать возврат (Payments),
        // уведомить клиента и гида (Notifications) через публикацию BookingCancelledEvent
        // (WasApproved = true для тех, что были Approved).
    }
}
