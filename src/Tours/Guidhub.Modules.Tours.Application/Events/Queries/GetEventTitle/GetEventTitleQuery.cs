using MediatR;

namespace Guidhub.Modules.Tours.Application.Events.Queries.GetEventTitle;

public sealed record GetEventTitleQuery(Guid EventId) : IRequest<string>;
