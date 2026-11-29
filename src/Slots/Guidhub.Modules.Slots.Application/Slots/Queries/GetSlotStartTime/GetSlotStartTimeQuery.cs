using MediatR;

namespace Guidhub.Modules.Slots.Application.Queries.GetSlotStartTime;

public sealed record GetSlotStartTimeQuery(Guid SlotId) : IRequest<DateTime>;
