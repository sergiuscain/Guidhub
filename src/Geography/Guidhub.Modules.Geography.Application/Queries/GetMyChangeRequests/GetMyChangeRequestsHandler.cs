using Guidhub.Modules.Geography.Application.Common;
using Guidhub.Modules.Geography.Application.Queries.GetChangeRequests;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Geography.Application.Queries.GetMyChangeRequests;

public sealed class GetMyChangeRequestsHandler : IRequestHandler<GetMyChangeRequestsQuery, List<ChangeRequestDto>>
{
    private readonly IGeographyDbContext _db;

    public GetMyChangeRequestsHandler(IGeographyDbContext db)
    {
        _db = db;
    }

    public async Task<List<ChangeRequestDto>> Handle(GetMyChangeRequestsQuery request, CancellationToken ct)
    {
        return await _db.GeographyChangeRequests
            .AsNoTracking()
            .Where(r => r.RequestedByUserId == request.UserId)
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
