using MediatR;

namespace Guidhub.Modules.Slots.Application.Slots.Queries.GetMySlots;

public sealed record GetMySlotsQuery(Guid EventId, Guid GuidId) : IRequest<List<MySlotDto>>;
