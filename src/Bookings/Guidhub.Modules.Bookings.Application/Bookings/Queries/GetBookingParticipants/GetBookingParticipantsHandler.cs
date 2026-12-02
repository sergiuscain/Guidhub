using Guidhub.Modules.Bookings.Application.Common;
using Guidhub.Shared.Contracts.Bookings;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Bookings.Application.Bookings.Queries.GetBookingParticipants;

public sealed class GetBookingParticipantsHandler
    : IRequestHandler<GetBookingParticipantsQuery, BookingParticipantsDto>
{
    private readonly IBookingsDbContext _db;

    public GetBookingParticipantsHandler(IBookingsDbContext db)
    {
        _db = db;
    }

    public async Task<BookingParticipantsDto> Handle(GetBookingParticipantsQuery request, CancellationToken ct)
    {
        BookingParticipantsDto? result = await _db.Bookings
            .Where(b => b.Id == request.BookingId)
            .Select(b => new BookingParticipantsDto(b.GuideId, b.ClientUserId))
            .FirstOrDefaultAsync(ct);

        if (result is null)
            throw new KeyNotFoundException("Booking not found.");

        return result;
    }
}
