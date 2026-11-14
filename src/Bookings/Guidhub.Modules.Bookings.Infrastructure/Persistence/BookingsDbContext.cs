using Guidhub.Modules.Bookings.Application.Common;
using Guidhub.Modules.Bookings.Domain.Bookings;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Bookings.Infrastructure.Persistence;

public sealed class BookingsDbContext : DbContext, IBookingsDbContext
{
    public BookingsDbContext(DbContextOptions<BookingsDbContext> options) : base(options) { }

    public DbSet<Booking> Bookings => Set<Booking>();
    public DbSet<BookingChild> BookingChildren => Set<BookingChild>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("bookings");
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(BookingsDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
