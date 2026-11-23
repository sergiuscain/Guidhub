using Guidhub.Modules.Accounts.Application.Users.Queries.CheckUserRole;
using Guidhub.Modules.Bookings.Application.Common;
using Guidhub.Modules.Bookings.Domain.Bookings;
using Guidhub.Shared.Events;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Bookings.Application.Bookings.Commands.CancelBooking;

public sealed class CancelBookingHandler : IRequestHandler<CancelBookingCommand, Unit>
{
    private readonly IBookingsDbContext _db;
    private readonly IMediator _mediator;
    private readonly IPublisher _publisher;

    public CancelBookingHandler(IBookingsDbContext db, IMediator mediator, IPublisher publisher)
    {
        _db = db;
        _mediator = mediator;
        _publisher = publisher;
    }

    public async Task<Unit> Handle(CancelBookingCommand request, CancellationToken ct)
    {
        // Проверяем, является ли пользователь гидом в базе Accounts
        bool isGuide = await _mediator.Send(new CheckUserRoleQuery(request.UserId, "Guide"), ct);

        Booking? booking;

        if (isGuide)
        {
            // Гид может отменить свою заявку в любом статусе
            booking = await _db.Bookings.FirstOrDefaultAsync(
                b => b.Id == request.BookingId && b.GuideId == request.UserId && !b.IsCancelled, ct);
        }
        else
        {
            // Клиент может отменить только в статусе Requested
            booking = await _db.Bookings.FirstOrDefaultAsync(
                b => b.Id == request.BookingId && b.ClientUserId == request.UserId && !b.IsCancelled, ct);

            if (booking != null && booking.Status != BookingStatus.Requested)
                throw new InvalidOperationException("You can only cancel a booking while it is in Requested status.");
        }

        if (booking == null)
            throw new UnauthorizedAccessException("Booking not found or you don't have permission to cancel it.");

        bool wasApproved = booking.Status == BookingStatus.Approved;

        booking.IsCancelled = true;
        booking.CancelledAt = DateTime.UtcNow;
        booking.CancelledBy = isGuide ? CancelledBy.Guide : CancelledBy.Client;
        booking.Status = BookingStatus.Cancelled;
        booking.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(ct);

        // Публикуем событие для других модулей (Slots, Payments)
        await _publisher.Publish(new BookingCancelledEvent(
            booking.Id,
            booking.SlotId,
            wasApproved,
            booking.AdultsCount,
            booking.ChildrenCount
        ), ct);
        // TODO: Обработать событие: например, вернуть слот в доступные, отменить платежи, уведомить пользователя об отменеи т.д.
        return Unit.Value;
    }
}
