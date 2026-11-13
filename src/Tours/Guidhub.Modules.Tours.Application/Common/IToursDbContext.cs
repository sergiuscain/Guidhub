using Guidhub.Modules.Tours.Domain.Events;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Tours.Application.Common;

public interface IToursDbContext
{
    DbSet<Event> Events { get; }
    DbSet<EventPhoto> EventPhotos { get; }
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
