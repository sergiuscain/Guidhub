using MediatR;

namespace Guidhub.Modules.Slots.Application.Slots.Queries.GetPublicSlots;

public sealed record GetPublicSlotsQuery(Guid EventId) : IRequest<List<PublicSlotDto>>;
