using Guidhub.Modules.Accounts.Domain.Guides;
using Guidhub.Modules.Accounts.Domain.Users;
using Guidhub.Modules.Accounts.Infrastructure.Persistence;
using Guidhub.Modules.Slots.Domain.Slots;
using Guidhub.Modules.Slots.Infrastructure.Persistence;
using Guidhub.Modules.Tours.Domain.Events;
using Guidhub.Modules.Tours.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Api.Seed;
// TODO: удалить этот класс.
// В Prode сидов не будет.
// Первому пользователю (себе) админку дам вручную,
// остальным (модератарам) через интерфейс модуля Admin
// (надо будет добавить эндпоинты и MediatR команды)
public static class DevSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using IServiceScope scope = services.CreateScope();
        IServiceProvider sp = scope.ServiceProvider;

        AccountsDbContext accountsDb = sp.GetRequiredService<AccountsDbContext>();
        ToursDbContext toursDb = sp.GetRequiredService<ToursDbContext>();
        SlotsDbContext slotsDb = sp.GetRequiredService<SlotsDbContext>();

        // 1. Создаем dev (если еще нет)
        User? dev = await accountsDb.Users.FirstOrDefaultAsync(u => u.Username == "dev");
        if (dev == null)
        {
            dev = User.Create(9990001, null, "dev", "dev", "dev dev", "+79990000001");
            accountsDb.Users.Add(dev);
            accountsDb.UserRoles.Add(new UserRole { UserId = dev.Id, RoleId = 1, AssignedAt = DateTime.UtcNow }); // User
            accountsDb.UserRoles.Add(new UserRole { UserId = dev.Id, RoleId = 2, AssignedAt = DateTime.UtcNow }); // Guide
            accountsDb.UserRoles.Add(new UserRole { UserId = dev.Id, RoleId = 3, AssignedAt = DateTime.UtcNow }); // Moderator
            accountsDb.UserRoles.Add(new UserRole { UserId = dev.Id, RoleId = 4, AssignedAt = DateTime.UtcNow }); // Admin

            Guide guide = Guide.Create(dev.Id, "СБП: +79990000001");
            guide.UpdateBio("Профессиональный dev");
            accountsDb.Guides.Add(guide);
        }
        await accountsDb.SaveChangesAsync();
    }
}
