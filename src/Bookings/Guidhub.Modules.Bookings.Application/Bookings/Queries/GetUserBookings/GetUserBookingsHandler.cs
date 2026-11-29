using Guidhub.Modules.Bookings.Application.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Bookings.Application.Bookings.Queries.GetUserBookings;

public sealed class GetUserBookingsHandler : IRequestHandler<GetUserBookingsQuery, List<UserBookingsDto>>
{
    private readonly IBookingsDbContext _db;

    public GetUserBookingsHandler(IBookingsDbContext db)
    {
        _db = db;
    }

    public async Task<List<UserBookingsDto>> Handle(GetUserBookingsQuery request, CancellationToken ct)
    {
        return await _db.Bookings
            .AsNoTracking()
            .Where(b => b.ClientUserId == request.userId)
            .OrderByDescending(b => b.CreatedAt)
            .Select(b => new UserBookingsDto(
                b.Id,
                b.EventId,
                b.EventTitle,
                b.SlotId,
                b.SlotStartTime,
                b.AdultsCount,
                b.ChildrenCount,
                b.Status.ToString(),
                b.CreatedAt
            ))
            .ToListAsync(ct);
    }
}
