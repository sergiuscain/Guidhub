using Guidhub.Modules.Admin.Domain.Audit;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Admin.Application.Common;

public interface IAdminDbContext
{
    DbSet<AuditLog> AuditLogs { get; }
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
