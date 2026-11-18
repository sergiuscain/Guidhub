using Guidhub.Modules.Payments.Application.Common;
using Guidhub.Modules.Payments.Domain.Payments;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Payments.Infrastructure.Persistence;

public sealed class PaymentsDbContext : DbContext, IPaymentsDbContext
{
    public PaymentsDbContext(DbContextOptions<PaymentsDbContext> options) : base(options) { }

    public DbSet<Payment> Payments => Set<Payment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema("payments");
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(PaymentsDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
