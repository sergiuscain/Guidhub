using MediatR;

namespace Guidhub.Modules.Slots.Application.Slots.Commands.CancelSlot;

public sealed record CancelSlotCommand(Guid SlotId, Guid GuideId) : IRequest<Unit>;
