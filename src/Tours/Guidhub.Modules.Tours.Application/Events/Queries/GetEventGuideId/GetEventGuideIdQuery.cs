using MediatR;

namespace Guidhub.Modules.Tours.Application.Events.Queries.GetEventGuideId;

public sealed record GetEventGuideIdQuery(Guid EventId) : IRequest<Guid>;
