using Guidhub.Modules.Bookings.Application.Common;
using Guidhub.Modules.Bookings.Domain.Bookings;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Bookings.Application.Bookings.Commands.ApproveBooking;

public sealed class ApproveBookingHandler : IRequestHandler<ApproveBookingCommand, Unit>
{
    private readonly IBookingsDbContext _db;

    public ApproveBookingHandler(IBookingsDbContext db)
    {
        _db = db;
    }

    public async Task<Unit> Handle(ApproveBookingCommand request, CancellationToken ct)
    {
        // Ищем заявку, которая принадлежит этому гиду и находится в статусе Requested
        var booking = await _db.Bookings.FirstOrDefaultAsync(
            b => b.Id == request.BookingId
              && b.GuideId == request.GuideId
              && b.Status == BookingStatus.Requested, ct);

        if (booking == null)
            throw new InvalidOperationException("Booking not found or already processed.");

        booking.Status = BookingStatus.Approved;
        booking.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(ct);

        // TODO: Здесь будет публикация события BookingApproved (в шаге 9.5),
        // чтобы Slots увеличил BookedCount, а Payments создал платеж.

        return Unit.Value;
    }
}
