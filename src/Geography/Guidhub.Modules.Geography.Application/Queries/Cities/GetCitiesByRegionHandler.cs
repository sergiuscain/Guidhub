using Guidhub.Modules.Geography.Application.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Geography.Application.Queries.Cities;

public sealed class GetCitiesByRegionHandler : IRequestHandler<GetCitiesByRegionQuery, List<CityDto>>
{
    private readonly IGeographyDbContext _db;
    public GetCitiesByRegionHandler(IGeographyDbContext db)
    {
        _db = db;
    }

    public async Task<List<CityDto>> Handle(GetCitiesByRegionQuery request, CancellationToken ct)
    {
        return await _db.Cities
            .Where(c => c.RegionId == request.RegionId && c.IsActive)
            .OrderBy(c => c.Name)
            .Select(c => new CityDto(c.Id, c.RegionId, c.Name))
            .ToListAsync(ct);
    }
}
