using MediatR;

namespace Guidhub.Modules.Tours.Application.Events.Commands.PublishEvent;

public sealed record PublishEventCommand(Guid EventId, Guid GuideId) : IRequest<Unit>;
