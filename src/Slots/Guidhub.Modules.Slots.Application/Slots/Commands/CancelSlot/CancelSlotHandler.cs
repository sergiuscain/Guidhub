using Guidhub.Modules.Slots.Application.Common;
using Guidhub.Modules.Slots.Domain.Slots;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Slots.Application.Slots.Commands.CancelSlot;

public sealed class CancelSlotHandler : IRequestHandler<CancelSlotCommand, Unit>
{
    private readonly ISlotsDbContext _db;
    public CancelSlotHandler(ISlotsDbContext db) => _db = db;

    public async Task<Unit> Handle(CancelSlotCommand request, CancellationToken ct)
    {
        var slot = await _db.Slots.FirstOrDefaultAsync(
            s => s.Id == request.SlotId && s.GuideId == request.GuideId, ct);

        if (slot == null)
            throw new UnauthorizedAccessException("Slot not found or access denied.");

        if (slot.Status == SlotStatus.Cancelled)
            return Unit.Value; // Уже отменен

        slot.Status = SlotStatus.Cancelled;
        slot.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(ct);
        return Unit.Value;
    }
}
