using Guidhub.Modules.Tours.Application.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Tours.Application.Events.Queries.GetGuideEvents;

public sealed class GetGuideEventsHandler : IRequestHandler<GetGuideEventsQuery, List<GuideEventShortDto>>
{
    private readonly IToursDbContext _db;
    public GetGuideEventsHandler(IToursDbContext db)
    {
        _db = db;
    }

    public async Task<List<GuideEventShortDto>> Handle(GetGuideEventsQuery request, CancellationToken ct)
    {
        return await _db.Events
            .AsNoTracking()
            .Where(e => e.GuideId == request.GuideId
                     && e.DeletedAt == null
                     && (e.Status == Domain.Events.EventStatus.Published || e.Status == Domain.Events.EventStatus.Archived))
            .OrderByDescending(e => e.CreatedAt)
            .Select(e => new GuideEventShortDto(
                e.Id, e.Title, e.CoverPhotoUrl, e.Price, e.Status.ToString()))
            .ToListAsync(ct);
    }
}
