using Guidhub.Modules.Bookings.Application.Common;
using Guidhub.Modules.Bookings.Domain.Bookings;
using Guidhub.Modules.Slots.Application.Queries.CheckSlotAvailability;
using Guidhub.Shared.Events;
using Guidhub.Shared.Exceptions;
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
        // 1. Бронь существует?
        Booking? booking = await _db.Bookings
            .FirstOrDefaultAsync(b => b.Id == request.BookingId, ct);

        if (booking is null)
            throw new KeyNotFoundException("Booking not found.");

        // 2. Бронь принадлежит этому гиду?
        if (booking.GuideId != request.GuideId)
            throw new ForbiddenException("You do not own this booking.");

        // 3. Статус позволяет подтвердить?
        if (booking.Status != BookingStatus.Requested)
            throw new InvalidOperationException("Only bookings in Requested status can be approved.");

        // 4. Есть ли ещё места?
        int totalSeats = booking.AdultsCount + booking.ChildrenCount;
        SlotAvailabilityResult availability = await _mediator.Send(
            new CheckSlotAvailabilityQuery(booking.SlotId, totalSeats), ct);

        if (!availability.IsAvailable)
            throw new InvalidOperationException("Not enough seats available in this slot to approve the booking.");

        booking.Status = BookingStatus.Approved;
        booking.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(ct);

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

        // TODO (следующий сценарий): обработчик BookingApprovedEvent — уведомить клиента, создать платёж.
        return Unit.Value;
    }
}
