using Guidhub.Modules.Accounts.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Api.Jobs;

public class DeleteExpiredUsersJob
{
    private readonly AccountsDbContext _db;

    public DeleteExpiredUsersJob(AccountsDbContext db)
    {
        _db = db;
    }

    public async Task ExecuteAsync()
    {
        var cutoffDate = DateTime.UtcNow.AddDays(-30);

        // Ищем всех, кто помечен на удаление более 30 дней назад
        var expiredUsers = await _db.Users
            .Where(u => u.DeletedAt != null && u.DeletedAt <= cutoffDate)
            .ToListAsync();

        if (expiredUsers.Any())
        {
            _db.Users.RemoveRange(expiredUsers);
            await _db.SaveChangesAsync();
        }
    }
}
