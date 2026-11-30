using Guidhub.Modules.Tours.Application.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Tours.Application.Events.Queries.GetEventGuideId;

public sealed class GetEventGuideIdHandler : IRequestHandler<GetEventGuideIdQuery, Guid>
{
    private readonly IToursDbContext _db;

    public GetEventGuideIdHandler(IToursDbContext db)
    {
        _db = db;
    }

    public async Task<Guid> Handle(GetEventGuideIdQuery request, CancellationToken ct)
    {
        Guid? guideId = await _db.Events
            .Where(e => e.Id == request.EventId && e.DeletedAt == null)
            .Select(e => (Guid?)e.GuideId)
            .FirstOrDefaultAsync(ct);

        if (guideId is null)
            throw new KeyNotFoundException("Event not found.");

        return guideId.Value;
    }
}
