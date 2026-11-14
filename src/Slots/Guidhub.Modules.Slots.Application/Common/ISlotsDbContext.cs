using Guidhub.Modules.Slots.Domain.Slots;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Slots.Application.Common;

public interface ISlotsDbContext
{
    DbSet<Slot> Slots { get; }
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
