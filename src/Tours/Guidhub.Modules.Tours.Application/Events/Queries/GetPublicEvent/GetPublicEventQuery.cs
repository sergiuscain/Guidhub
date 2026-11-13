using MediatR;

namespace Guidhub.Modules.Tours.Application.Events.Queries.GetPublicEvent;

public sealed record GetPublicEventQuery(Guid EventId) : IRequest<PublicEventDto>;
