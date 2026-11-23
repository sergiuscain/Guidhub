using Guidhub.Modules.Slots.Application.Common;
using Guidhub.Modules.Slots.Domain.Slots;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Slots.Application.Slots.Commands.CancelSlot;

public sealed class CancelSlotHandler : IRequestHandler<CancelSlotCommand, Unit>
{
    private readonly ISlotsDbContext _db;
    public CancelSlotHandler(ISlotsDbContext db)
    {
        _db = db;
    }

    public async Task<Unit> Handle(CancelSlotCommand request, CancellationToken ct)
    {
        Slot? slot = await _db.Slots.FirstOrDefaultAsync(
            s => s.Id == request.SlotId && s.GuideId == request.GuideId, ct);

        if (slot == null)
            throw new UnauthorizedAccessException("Slot not found or access denied.");

        if (slot.Status == SlotStatus.Cancelled)
            return Unit.Value; // Уже отменен

        slot.Status = SlotStatus.Cancelled;
        slot.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(ct);
        // TODO: Уведомить пользователя о том, что слот был отменен, отменить все бронирования (статус поменять на Cancelled),
        // сообщить пользователю, что гид должен вернуть деньги в ближайшее время и просьба обратиться к гиду и т.д.
        return Unit.Value;
    }
}
