namespace Guidhub.Modules.Slots.Application.Slots.Queries.GetPublicSlots;

public sealed record PublicSlotDto(
    Guid Id,
    DateTime StartsAt,
    int Capacity,
    int AvailableSeats // Вычисляемое поле: Capacity - BookedCount
);
