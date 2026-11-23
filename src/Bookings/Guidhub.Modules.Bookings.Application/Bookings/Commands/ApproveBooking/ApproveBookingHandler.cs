using Guidhub.Modules.Bookings.Application.Common;
using Guidhub.Modules.Bookings.Domain.Bookings;
using Guidhub.Modules.Slots.Application.Queries.CheckSlotAvailability;
using Guidhub.Shared.Events;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Bookings.Application.Bookings.Commands.ApproveBooking;

public sealed class ApproveBookingHandler : IRequestHandler<ApproveBookingCommand, Unit>
{
    private readonly IBookingsDbContext _db;
    private readonly IPublisher _publisher;
    private readonly IMediator _mediator;

    public ApproveBookingHandler(IBookingsDbContext db, IPublisher publisher, IMediator mediator)
    {
        _db = db;
        _publisher = publisher;
        _mediator = mediator;
    }

    public async Task<Unit> Handle(ApproveBookingCommand request, CancellationToken ct)
    {
        // Ищем заявку, которая принадлежит этому гиду и находится в статусе Requested
        Booking? booking = await _db.Bookings.FirstOrDefaultAsync(
            b => b.Id == request.BookingId
              && b.GuideId == request.GuideId
              && b.Status == BookingStatus.Requested, ct);

        if (booking == null)
            throw new InvalidOperationException("Booking not found or already processed.");

        // Проверяем, есть ли еще места перед подтверждением!
        int totalSeats = booking.AdultsCount + booking.ChildrenCount;
        bool isAvailable = await _mediator.Send(new CheckSlotAvailabilityQuery(booking.SlotId, totalSeats), ct);
        if (!isAvailable)
            throw new InvalidOperationException("Not enough seats available in this slot to approve the booking.");

        booking.Status = BookingStatus.Approved;
        booking.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(ct);

        // Публикуем событие
        await _publisher.Publish(new BookingApprovedEvent(
            booking.Id,
            booking.SlotId,
            booking.EventId,
            booking.GuideId,
            booking.ClientUserId,
            booking.AdultsCount,
            booking.ChildrenCount,
            booking.AmountToPay
        ), ct);
        // TODO: Отправка уведомления клиенту о том, что его бронирование было одобрено. (Событие опубликовано, сделать обработку события)
        return Unit.Value;
    }
}
