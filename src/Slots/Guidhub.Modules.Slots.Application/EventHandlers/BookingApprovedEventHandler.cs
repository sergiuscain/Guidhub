using Guidhub.Modules.Slots.Application.Common;
using Guidhub.Modules.Slots.Domain.Slots;
using Guidhub.Shared.Events;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Slots.Application.EventHandlers;

public sealed class BookingApprovedEventHandler : INotificationHandler<BookingApprovedEvent>
{
    private readonly ISlotsDbContext _db;

    public BookingApprovedEventHandler(ISlotsDbContext db)
    {
        _db = db;
    }

    public async Task Handle(BookingApprovedEvent notification, CancellationToken ct)
    {
        Console.WriteLine("[DEBUG] Event handler started.");
        // Временный лог, чтобы убедиться, что событие ловится
        Console.WriteLine($"[EVENT] BookingApproved received: BookingId={notification.BookingId}, SlotId={notification.SlotId}");

        Slot? slot = await _db.Slots.FirstOrDefaultAsync(s => s.Id == notification.SlotId, ct);
        if (slot == null)
        {
            Console.WriteLine($"[EVENT] Slot {notification.SlotId} NOT FOUND!");
            return;
        }

        // Увеличиваем счетчик забронированных мест
        slot.BookedCount += (notification.AdultsCount + notification.ChildrenCount);

        // Если мест больше нет, меняем статус на Full
        if (slot.BookedCount >= slot.Capacity)
            slot.Status = SlotStatus.Full;

        slot.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);

        Console.WriteLine($"[EVENT] Slot {slot.Id} BookedCount updated to {slot.BookedCount}");
    }
}
