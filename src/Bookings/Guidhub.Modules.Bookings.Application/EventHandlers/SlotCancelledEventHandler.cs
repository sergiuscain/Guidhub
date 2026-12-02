using Guidhub.Modules.Bookings.Application.Common;
using Guidhub.Modules.Bookings.Domain.Bookings;
using Guidhub.Shared.Contracts.Payments;
using Guidhub.Shared.Events;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Bookings.Application.EventHandlers;

public sealed class SlotCancelledEventHandler : INotificationHandler<SlotCancelledEvent>
{
    private readonly IBookingsDbContext _db;
    private readonly IMediator _mediator;
    private readonly IPublisher _publisher;

    public SlotCancelledEventHandler(
        IBookingsDbContext db,
        IMediator mediator,
        IPublisher publisher)
    {
        _db = db;
        _mediator = mediator;
        _publisher = publisher;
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

        // Запоминаем, какие были Approved (до изменения статуса)
        List<(Booking Booking, bool WasApproved)> toProcess = activeBookings
            .Select(b => (b, b.Status == BookingStatus.Approved))
            .ToList();

        // 1. Отменяем все брони
        foreach (Booking booking in activeBookings)
        {
            booking.IsCancelled = true;
            booking.CancelledAt = now;
            booking.CancelledBy = CancelledBy.SlotCancelled;
            booking.Status = BookingStatus.Cancelled;
            booking.UpdatedAt = now;
        }

        await _db.SaveChangesAsync(ct);

        // 2. Для каждой: отменить платёж (если был Approved), затем уведомить
        foreach ((Booking booking, bool wasApproved) in toProcess)
        {
            if (wasApproved)
            {
                await _mediator.Send(new CancelPaymentByBookingCommand(booking.Id), ct);
            }

            await _publisher.Publish(new BookingCancelledEvent(
                booking.Id,
                booking.SlotId,
                wasApproved,
                booking.AdultsCount,
                booking.ChildrenCount
            ), ct);
        }
    }
}
