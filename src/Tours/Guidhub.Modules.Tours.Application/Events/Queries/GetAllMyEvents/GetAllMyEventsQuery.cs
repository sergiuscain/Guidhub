using Guidhub.Modules.Tours.Domain.Events;
using MediatR;

namespace Guidhub.Modules.Tours.Application.Events.Queries.GetAllMyEvents;

public sealed record GetAllMyEventsQuery(Guid UserId) : IRequest<List<Event>>; 
