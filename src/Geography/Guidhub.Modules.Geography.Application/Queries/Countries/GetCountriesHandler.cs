using Guidhub.Modules.Geography.Application.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Geography.Application.Queries.Countries;

public sealed class GetCountriesHandler : IRequestHandler<GetCountriesQuery, List<CountryDto>>
{
    private readonly IGeographyDbContext _db;
    public GetCountriesHandler(IGeographyDbContext db)
    {
        _db = db;
    }

    public async Task<List<CountryDto>> Handle(GetCountriesQuery request, CancellationToken ct)
    {
        return await _db.Countries
            .Where(c => c.IsActive)
            .OrderBy(c => c.Name)
            .Select(c => new CountryDto(c.Id, c.Name, c.Code))
            .ToListAsync(ct);
    }
}
