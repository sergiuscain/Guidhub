using Guidhub.Modules.Payments.Domain.Payments;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Payments.Application.Common;

public interface IPaymentsDbContext
{
    DbSet<Payment> Payments { get; }
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
