using Guidhub.Modules.Slots.Application.Common;
using Guidhub.Modules.Slots.Domain.Slots;
using Guidhub.Shared.Events;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Slots.Application.EventHandlers;

public sealed class BookingCancelledEventHandler : INotificationHandler<BookingCancelledEvent>
{
    private readonly ISlotsDbContext _db;

    public BookingCancelledEventHandler(ISlotsDbContext db)
    {
        _db = db;
    }

    public async Task Handle(BookingCancelledEvent notification, CancellationToken ct)
    {
        // Если заявка не была Approved, счетчик не менялся, и делать нечего
        if (!notification.WasApproved) return;

        Console.WriteLine($"[EVENT] BookingCancelled received: BookingId={notification.BookingId}, SlotId={notification.SlotId}");

        Slot? slot = await _db.Slots.FirstOrDefaultAsync(s => s.Id == notification.SlotId, ct);
        if (slot == null) return;

        // Вычитаем точное количество людей
        slot.BookedCount -= (notification.AdultsCount + notification.ChildrenCount);

        // Защита от отрицательного значения
        if (slot.BookedCount < 0) slot.BookedCount = 0;

        // Если слот был заполнен, но места освободились — снова делаем его активным
        if (slot.Status == SlotStatus.Full && slot.BookedCount < slot.Capacity)
            slot.Status = SlotStatus.Active;

        slot.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);

        Console.WriteLine($"[EVENT] Slot {slot.Id} BookedCount reduced to {slot.BookedCount}");
    }
}
