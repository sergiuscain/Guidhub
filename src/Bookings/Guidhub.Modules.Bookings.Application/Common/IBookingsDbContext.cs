using Guidhub.Modules.Bookings.Domain.Bookings;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Bookings.Application.Common;

public interface IBookingsDbContext
{
    DbSet<Booking> Bookings { get; }
    DbSet<BookingChild> BookingChildren { get; }
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
