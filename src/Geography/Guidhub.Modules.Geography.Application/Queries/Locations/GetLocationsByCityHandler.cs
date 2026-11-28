using Guidhub.Modules.Geography.Application.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Geography.Application.Queries.Locations;

public sealed class GetLocationsByCityHandler : IRequestHandler<GetLocationsByCityQuery, List<LocationDto>>
{
    private readonly IGeographyDbContext _db;
    public GetLocationsByCityHandler(IGeographyDbContext db)
    {
        _db = db;
    }

    public async Task<List<LocationDto>> Handle(GetLocationsByCityQuery request, CancellationToken ct)
    {
        return await _db.Locations
            .Where(l => l.CityId == request.CityId && l.IsActive)
            .OrderBy(l => l.Name)
            .Select(l => new LocationDto(l.Id, l.CityId, l.Name, l.Description))
            .ToListAsync(ct);
    }
}
