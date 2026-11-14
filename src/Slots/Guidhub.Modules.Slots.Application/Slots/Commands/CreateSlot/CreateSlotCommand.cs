using MediatR;

namespace Guidhub.Modules.Slots.Application.Slots.Commands.CreateSlot;

public sealed record CreateSlotCommand(
    Guid GuideId,
    Guid EventId,
    DateTime StartsAt,
    int Capacity
) : IRequest<Guid>;
