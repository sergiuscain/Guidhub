using Guidhub.Modules.Slots.Application.Common;
using Guidhub.Modules.Slots.Domain.Slots;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Slots.Application.Slots.Queries.GetPublicSlots;

public sealed class GetPublicSlotsHandler : IRequestHandler<GetPublicSlotsQuery, List<PublicSlotDto>>
{
    private readonly ISlotsDbContext _db;

    public GetPublicSlotsHandler(ISlotsDbContext db)
    {
        _db = db;
    }

    public async Task<List<PublicSlotDto>> Handle(GetPublicSlotsQuery request, CancellationToken ct)
    {
        DateTime now = DateTime.UtcNow;

        return await _db.Slots
            .AsNoTracking()
            .Where(s => s.EventId == request.EventId
                     && s.Status == SlotStatus.Active
                     && s.StartsAt > now)
            .OrderBy(s => s.StartsAt)
            .Select(s => new PublicSlotDto(
                s.Id,
                s.StartsAt,
                s.Capacity,
                s.Capacity - s.BookedCount))
            .ToListAsync(ct);
    }
}
