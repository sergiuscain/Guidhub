using MediatR;

namespace Guidhub.Modules.Tours.Application.Events.Commands.DeleteEvent;

public sealed record DeleteEventCommand(Guid EventId, Guid GuideId) : IRequest<Unit>;
