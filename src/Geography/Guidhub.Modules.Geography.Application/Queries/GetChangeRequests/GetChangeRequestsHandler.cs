using Guidhub.Modules.Geography.Application.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Geography.Application.Queries.GetChangeRequests;

public sealed class GetChangeRequestsHandler : IRequestHandler<GetChangeRequestsQuery, List<ChangeRequestDto>>
{
    private readonly IGeographyDbContext _db;
    public GetChangeRequestsHandler(IGeographyDbContext db)
    {
        _db = db;
    }

    public async Task<List<ChangeRequestDto>> Handle(GetChangeRequestsQuery request, CancellationToken ct)
    {
        return await _db.GeographyChangeRequests
            .AsNoTracking()
            .OrderByDescending(r => r.CreatedAt)
            .Select(r => new ChangeRequestDto(
                r.Id,
                r.RequestedByUserId,
                r.RequestedText,
                r.Comment,
                r.Status.ToString(),
                r.ModeratorComment,
                r.ReviewedAt,
                r.CreatedAt))
            .ToListAsync(ct);
    }
}
