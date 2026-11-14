using Guidhub.Shared.Primitives;

namespace Guidhub.Modules.Slots.Domain.Slots;

public sealed class Slot : Entity
{
    public Guid EventId { get; set; }
    public Guid GuideId { get; set; } // Денормализация для быстрого доступа
    public DateTime StartsAt { get; set; }
    public int Capacity { get; set; }
    public int BookedCount { get; set; }
    public SlotStatus Status { get; set; } = SlotStatus.Active;
}
