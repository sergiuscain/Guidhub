using Guidhub.Modules.Bookings.Application.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Bookings.Application.Bookings.Queries.GetGuideBookings;

public sealed class GetGuideBookingsHandler : IRequestHandler<GetGuideBookingsQuery, List<GuideBookingDto>>
{
    private readonly IBookingsDbContext _db;

    public GetGuideBookingsHandler(IBookingsDbContext db)
    {
        _db = db;
    }

    public async Task<List<GuideBookingDto>> Handle(GetGuideBookingsQuery request, CancellationToken ct)
    {
        return await _db.Bookings
            .AsNoTracking()
            .Where(b => b.GuideId == request.GuideId)
            .OrderByDescending(b => b.CreatedAt)
            .Select(b => new GuideBookingDto(
                b.Id,
                b.EventId,
                b.SlotId,
                b.Phone,
                b.AdultsCount,
                b.ChildrenCount,
                b.Status.ToString(),
                b.CreatedAt
            ))
            .ToListAsync(ct);
    }
}
