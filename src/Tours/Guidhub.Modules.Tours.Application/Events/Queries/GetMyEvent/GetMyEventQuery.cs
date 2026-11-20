

using Guidhub.Modules.Tours.Domain.Events;
using MediatR;

namespace Guidhub.Modules.Tours.Application.Events.Queries.GetMyEvent;

public sealed record GetMyEventQuery(Guid UserId, Guid EventId) : IRequest<Event>;
