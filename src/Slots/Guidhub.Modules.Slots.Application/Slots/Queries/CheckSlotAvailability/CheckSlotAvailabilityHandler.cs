using Guidhub.Modules.Slots.Application.Common;
using Guidhub.Modules.Slots.Application.Queries.CheckSlotAvailability;
using Guidhub.Modules.Slots.Domain.Slots;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Slots.Application.Slots.Queries.CheckSlotAvailability;

public sealed class CheckSlotAvailabilityHandler
    : IRequestHandler<CheckSlotAvailabilityQuery, SlotAvailabilityResult>
{
    private readonly ISlotsDbContext _db;

    public CheckSlotAvailabilityHandler(ISlotsDbContext db)
    {
        _db = db;
    }

    public async Task<SlotAvailabilityResult> Handle(CheckSlotAvailabilityQuery request, CancellationToken ct)
    {
        Slot? slot = await _db.Slots.AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == request.SlotId, ct);

        if (slot is null)
            throw new KeyNotFoundException("Slot not found.");

        if (slot.Status != SlotStatus.Active)
            return new SlotAvailabilityResult(false, slot.EventId);

        if (slot.StartsAt < DateTime.UtcNow)
            return new SlotAvailabilityResult(false, slot.EventId);

        int availableSeats = slot.Capacity - slot.BookedCount;
        return new SlotAvailabilityResult(availableSeats >= request.RequestedSeats, slot.EventId);
    }
}
