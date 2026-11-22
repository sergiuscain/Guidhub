
using Guidhub.Modules.Slots.Application.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Slots.Application.Slots.Queries.GetMySlots;

public sealed class GetMySlotsHandler : IRequestHandler<GetMySlotsQuery, List<MySlotDto>>
{
    private readonly ISlotsDbContext _db;
    public GetMySlotsHandler(ISlotsDbContext db)
    {
        _db = db;
    }

    public async Task<List<MySlotDto>> Handle(GetMySlotsQuery request, CancellationToken cancellationToken)
    {
        return await _db.Slots
            .AsNoTracking()
            .Where(s => s.EventId == request.EventId && s.GuideId == request.GuidId)
            .OrderBy(s => s.StartsAt)
            .Select(s => new MySlotDto
            (s.Id,
                s.StartsAt,
                s.Capacity,
                s.Capacity - s.BookedCount,
                s.BookedCount,
                s.Status
                )
            ).ToListAsync();
    }
}
