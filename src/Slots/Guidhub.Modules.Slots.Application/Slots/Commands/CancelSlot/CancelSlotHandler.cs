using Guidhub.Modules.Slots.Application.Common;
using Guidhub.Modules.Slots.Domain.Slots;
using Guidhub.Shared.Events;
using Guidhub.Shared.Exceptions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Slots.Application.Slots.Commands.CancelSlot;

public sealed class CancelSlotHandler : IRequestHandler<CancelSlotCommand, Unit>
{
    private readonly ISlotsDbContext _db;
    private readonly IPublisher _publisher;

    public CancelSlotHandler(ISlotsDbContext db, IPublisher publisher)
    {
        _db = db;
        _publisher = publisher;
    }

    public async Task<Unit> Handle(CancelSlotCommand request, CancellationToken ct)
    {
        // 1. Слот существует?
        Slot? slot = await _db.Slots
            .FirstOrDefaultAsync(s => s.Id == request.SlotId, ct);

        if (slot is null)
            throw new KeyNotFoundException("Slot not found.");

        // 2. Слот принадлежит этому гиду?
        if (slot.GuideId != request.GuideId)
            throw new ForbiddenException("You do not own this slot.");

        // 3. Уже отменён — идемпотентно
        if (slot.Status == SlotStatus.Cancelled)
            return Unit.Value;

        // 4. Отмена
        slot.Status = SlotStatus.Cancelled;
        slot.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync(ct);

        // 5. Публикуем событие — Bookings отменит брони, Notifications уведомит
        await _publisher.Publish(new SlotCancelledEvent(
            slot.Id,
            slot.EventId,
            slot.GuideId
        ), ct);

        return Unit.Value;
    }
}
