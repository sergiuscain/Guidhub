
using Guidhub.Modules.Slots.Domain.Slots;

namespace Guidhub.Modules.Slots.Application.Slots.Queries.GetMySlots;

public sealed record MySlotDto(
    Guid Id,
    DateTime StartsAt,
    int Capacity,
    int AvailableSeats,
    int bookedCount,
    SlotStatus Status
);
