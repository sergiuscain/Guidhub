using Guidhub.Modules.Geography.Application.Common;
using Guidhub.Modules.Geography.Domain.ChangeRequests;
using Guidhub.Modules.Geography.Domain.Cities;
using Guidhub.Modules.Geography.Domain.Countries;
using Guidhub.Modules.Geography.Domain.Locations;
using Guidhub.Modules.Geography.Domain.Regions;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Geography.Infrastructure.Persistence;

public sealed class GeographyDbContext : DbContext, IGeographyDbContext
{
    public GeographyDbContext(DbContextOptions<GeographyDbContext> options) : base(options) { }

    public DbSet<Country> Countries => Set<Country>();
    public DbSet<Region> Regions => Set<Region>();
    public DbSet<City> Cities => Set<City>();
    public DbSet<Location> Locations => Set<Location>();
    public DbSet<GeographyChangeRequest> GeographyChangeRequests => Set<GeographyChangeRequest>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("geography");
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(GeographyDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
