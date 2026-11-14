using Guidhub.Modules.Slots.Application.Common;
using Guidhub.Modules.Slots.Domain.Slots;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Slots.Infrastructure.Persistence;

public sealed class SlotsDbContext : DbContext, ISlotsDbContext
{
    public SlotsDbContext(DbContextOptions<SlotsDbContext> options) : base(options) { }

    public DbSet<Slot> Slots => Set<Slot>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("slots");
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SlotsDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
