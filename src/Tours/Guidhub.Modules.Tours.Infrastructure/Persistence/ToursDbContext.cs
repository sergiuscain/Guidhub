using Guidhub.Modules.Tours.Application.Common;
using Guidhub.Modules.Tours.Domain.Events;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Tours.Infrastructure.Persistence;

public sealed class ToursDbContext : DbContext, IToursDbContext
{
    public ToursDbContext(DbContextOptions<ToursDbContext> options) : base(options) { }

    public DbSet<Event> Events => Set<Event>();
    public DbSet<EventPhoto> EventPhotos => Set<EventPhoto>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("tours");
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ToursDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
