using Guidhub.Modules.Bookings.Application.Common;
using Guidhub.Modules.Bookings.Domain.Bookings;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Bookings.Application.Bookings.Commands.RejectBooking;

public sealed class RejectBookingHandler : IRequestHandler<RejectBookingCommand, Unit>
{
    private readonly IBookingsDbContext _db;

    public RejectBookingHandler(IBookingsDbContext db)
    {
        _db = db;
    }

    public async Task<Unit> Handle(RejectBookingCommand request, CancellationToken ct)
    {
        Booking? booking = await _db.Bookings.FirstOrDefaultAsync(
            b => b.Id == request.BookingId
              && b.GuideId == request.GuideId
              && b.Status == BookingStatus.Requested, ct);

        if (booking == null)
            throw new InvalidOperationException("Booking not found or already processed.");

        booking.Status = BookingStatus.Rejected;
        booking.RejectReason = request.Reason;
        booking.RejectedAt = DateTime.UtcNow;
        booking.RejectedByUserId = request.GuideId;
        booking.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(ct);

        // TODO: Публикация события BookingRejected
        // TODO: Отправка уведомления пользователю о том, что его бронирование было отклонено
        return Unit.Value;
    }
}
