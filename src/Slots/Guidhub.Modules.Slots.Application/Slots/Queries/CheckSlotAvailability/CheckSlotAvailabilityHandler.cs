using Guidhub.Modules.Slots.Application.Common;
using Guidhub.Modules.Slots.Application.Queries.CheckSlotAvailability;
using Guidhub.Modules.Slots.Domain.Slots;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Slots.Application.Slots.Queries.CheckSlotAvailability;

public sealed class CheckSlotAvailabilityHandler : IRequestHandler<CheckSlotAvailabilityQuery, bool>
{
    private readonly ISlotsDbContext _db;

    public CheckSlotAvailabilityHandler(ISlotsDbContext db)
    {
        _db = db;
    }

    public async Task<bool> Handle(CheckSlotAvailabilityQuery request, CancellationToken ct)
    {
        Slot? slot = await _db.Slots.AsNoTracking().FirstOrDefaultAsync(s => s.Id == request.SlotId, ct);

        if (slot == null) return false;
        if (slot.Status != SlotStatus.Active) return false;
        if (slot.StartsAt < DateTime.UtcNow) return false;

        int availableSeats = slot.Capacity - slot.BookedCount;
        return availableSeats >= request.RequestedSeats;
    }
}
