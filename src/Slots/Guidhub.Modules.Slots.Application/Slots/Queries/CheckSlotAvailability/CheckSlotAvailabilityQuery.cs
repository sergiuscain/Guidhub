using MediatR;

namespace Guidhub.Modules.Slots.Application.Queries.CheckSlotAvailability;

public sealed record CheckSlotAvailabilityQuery(Guid SlotId, int RequestedSeats)
    : IRequest<SlotAvailabilityResult>;
