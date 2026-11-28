using Guidhub.Modules.Geography.Application.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Geography.Application.Queries.Regions;

public sealed class GetRegionsByCountryHandler : IRequestHandler<GetRegionsByCountryQuery, List<RegionDto>>
{
    private readonly IGeographyDbContext _db;
    public GetRegionsByCountryHandler(IGeographyDbContext db)
    {
        _db = db;
    }

    public async Task<List<RegionDto>> Handle(GetRegionsByCountryQuery request, CancellationToken ct)
    {
        return await _db.Regions
            .Where(r => r.CountryId == request.CountryId && r.IsActive)
            .OrderBy(r => r.Name)
            .Select(r => new RegionDto(r.Id, r.CountryId, r.Name))
            .ToListAsync(ct);
    }
}
