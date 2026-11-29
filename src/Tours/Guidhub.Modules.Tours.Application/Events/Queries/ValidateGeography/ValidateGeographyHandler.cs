using Guidhub.Modules.Geography.Application.Common;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Geography.Application.Queries.ValidateGeography;

public sealed class ValidateGeographyHandler : IRequestHandler<ValidateGeographyQuery, Unit>
{
    private readonly IGeographyDbContext _db;

    public ValidateGeographyHandler(IGeographyDbContext db)
    {
        _db = db;
    }

    public async Task<Unit> Handle(ValidateGeographyQuery request, CancellationToken ct)
    {
        // 1. Страна существует и активна
        bool countryOk = await _db.Countries
            .AnyAsync(c => c.Id == request.CountryId && c.IsActive, ct);
        if (!countryOk)
            throw new ArgumentException("Country not found or inactive.");

        // 2. Регион существует, активен и принадлежит стране
        bool regionOk = await _db.Regions
            .AnyAsync(r => r.Id == request.RegionId
                        && r.CountryId == request.CountryId
                        && r.IsActive, ct);
        if (!regionOk)
            throw new ArgumentException("Region not found, inactive, or does not belong to the specified country.");

        // 3. Город существует, активен и принадлежит региону
        bool cityOk = await _db.Cities
            .AnyAsync(c => c.Id == request.CityId
                        && c.RegionId == request.RegionId
                        && c.IsActive, ct);
        if (!cityOk)
            throw new ArgumentException("City not found, inactive, or does not belong to the specified region.");

        // 4. Локация существует, активна и принадлежит городу
        bool locationOk = await _db.Locations
            .AnyAsync(l => l.Id == request.LocationId
                        && l.CityId == request.CityId
                        && l.IsActive, ct);
        if (!locationOk)
            throw new ArgumentException("Location not found, inactive, or does not belong to the specified city.");

        return Unit.Value;
    }
}
