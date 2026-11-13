using Guidhub.Modules.Geography.Domain.ChangeRequests;
using Guidhub.Modules.Geography.Domain.Cities;
using Guidhub.Modules.Geography.Domain.Countries;
using Guidhub.Modules.Geography.Domain.Locations;
using Guidhub.Modules.Geography.Domain.Regions;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Geography.Application.Common;

public interface IGeographyDbContext
{
    DbSet<Country> Countries { get; }
    DbSet<Region> Regions { get; }
    DbSet<City> Cities { get; }
    DbSet<Location> Locations { get; }
    DbSet<GeographyChangeRequest> GeographyChangeRequests { get; }
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
