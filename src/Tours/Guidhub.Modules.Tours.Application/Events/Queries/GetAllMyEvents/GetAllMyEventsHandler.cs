using Guidhub.Modules.Tours.Application.Common;
using Guidhub.Modules.Tours.Application.Events.Queries.GetGuideEvents;
using Guidhub.Modules.Tours.Domain.Events;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Tours.Application.Events.Queries.GetAllMyEvents;

public sealed class GetAllMyEventsHandler : IRequestHandler<GetAllMyEventsQuery, List<Event>>
{
    private readonly IToursDbContext _db;
    public GetAllMyEventsHandler(IToursDbContext db)
    {
        _db = db;
    }

    public async Task<List<Event>> Handle(GetAllMyEventsQuery request, CancellationToken cancellationToken)
    {
        return await _db.Events
            .AsNoTracking()
            .Where(e => e.GuideId == request.UserId && e.DeletedAt == null)
            .OrderByDescending(e => e.CreatedAt)
            .ToListAsync(cancellationToken);
    }
}
