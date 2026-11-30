namespace Guidhub.Modules.Slots.Application.Queries.CheckSlotAvailability;

public sealed record SlotAvailabilityResult(bool IsAvailable, Guid EventId);
