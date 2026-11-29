using Guidhub.Modules.Slots.Application.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Slots.Application.Queries.GetSlotStartTime;

public sealed class GetSlotStartTimeHandler : IRequestHandler<GetSlotStartTimeQuery, DateTime>
{
    private readonly ISlotsDbContext _db;

    public GetSlotStartTimeHandler(ISlotsDbContext db)
    {
        _db = db;
    }

    public async Task<DateTime> Handle(GetSlotStartTimeQuery request, CancellationToken ct)
    {
        DateTime? startsAt = await _db.Slots
            .Where(s => s.Id == request.SlotId)
            .Select(s => (DateTime?)s.StartsAt)
            .FirstOrDefaultAsync(ct);

        if (startsAt is null)
            throw new KeyNotFoundException("Slot not found.");

        return startsAt.Value;
    }
}
