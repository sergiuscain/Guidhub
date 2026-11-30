using MediatR;

namespace Guidhub.Modules.Tours.Application.Events.Queries.ValidateEventOwnership;

public sealed record ValidateEventOwnershipQuery(Guid EventId, Guid GuideId) : IRequest<Unit>;
