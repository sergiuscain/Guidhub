using MediatR;

namespace Guidhub.Modules.Tours.Application.Events.Queries.GetEventPrice;

public sealed record GetEventPriceQuery(Guid EventId) : IRequest<decimal>;
