using MediatR;

namespace Guidhub.Modules.Tours.Application.Events.Queries.GetGuideEvents;

public sealed record GetGuideEventsQuery(Guid GuideId) : IRequest<List<GuideEventShortDto>>;
