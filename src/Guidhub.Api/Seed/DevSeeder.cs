using Guidhub.Modules.Accounts.Domain.Guides;
using Guidhub.Modules.Accounts.Domain.Users;
using Guidhub.Modules.Accounts.Infrastructure.Persistence;
using Guidhub.Modules.Slots.Domain.Slots;
using Guidhub.Modules.Slots.Infrastructure.Persistence;
using Guidhub.Modules.Tours.Domain.Events;
using Guidhub.Modules.Tours.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Api.Seed;

public static class DevSeeder
{
    public static async Task SeedAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var sp = scope.ServiceProvider;

        var accountsDb = sp.GetRequiredService<AccountsDbContext>();
        var toursDb = sp.GetRequiredService<ToursDbContext>();
        var slotsDb = sp.GetRequiredService<SlotsDbContext>();

        // 1. Создаем гида (если еще нет)
        var gid = await accountsDb.Users.FirstOrDefaultAsync(u => u.Username == "gid");
        if (gid == null)
        {
            gid = User.Create(9990001, "gid", "Гид", "Гид Гид", "+79990000001");
            accountsDb.Users.Add(gid);
            accountsDb.UserRoles.Add(new UserRole { UserId = gid.Id, RoleId = 1, AssignedAt = DateTime.UtcNow }); // User
            accountsDb.UserRoles.Add(new UserRole { UserId = gid.Id, RoleId = 2, AssignedAt = DateTime.UtcNow }); // Guide

            var guide = Guide.Create(gid.Id, "СБП: +79990000001");
            guide.UpdateBio("Профессиональный гид");
            accountsDb.Guides.Add(guide);
        }

        // 2. Создаем двух клиентов
        var cl1 = await accountsDb.Users.FirstOrDefaultAsync(u => u.Username == "cl1");
        if (cl1 == null)
        {
            cl1 = User.Create(9990002, "cl1", "Клиент", "Клиент Один", "+79990000002");
            accountsDb.Users.Add(cl1);
            accountsDb.UserRoles.Add(new UserRole { UserId = cl1.Id, RoleId = 1, AssignedAt = DateTime.UtcNow });
        }

        var cl2 = await accountsDb.Users.FirstOrDefaultAsync(u => u.Username == "cl2");
        if (cl2 == null)
        {
            cl2 = User.Create(9990003, "cl2", "Клиент", "Клиент Два", "+79990000003");
            accountsDb.Users.Add(cl2);
            accountsDb.UserRoles.Add(new UserRole { UserId = cl2.Id, RoleId = 1, AssignedAt = DateTime.UtcNow });
        }

        await accountsDb.SaveChangesAsync();

        // 3. Создаем мероприятие (если у гида еще нет мероприятий)
        var ev = await toursDb.Events.FirstOrDefaultAsync(e => e.GuideId == gid.Id);
        if (ev == null)
        {
            ev = new Event
            {
                Id = Guid.NewGuid(),
                GuideId = gid.Id,
                CountryId = 1,
                RegionId = 1,
                CityId = 1,
                LocationId = Guid.NewGuid(), // Заглушка, так как локации могут быть пустыми
                Title = "Тестовая экскурсия по городу",
                Description = "Это тестовое мероприятие, созданное автоматически для разработки.",
                Price = 1500,
                Currency = "RUB",
                DeparturePoint = "Центральная площадь",
                DurationMinutes = 120,
                Status = EventStatus.Published, // Сразу публикуем для тестов
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            toursDb.Events.Add(ev);
            await toursDb.SaveChangesAsync();
        }

        // 4. Создаем слот на завтра (если его еще нет)
        var slotDate = DateTime.UtcNow.AddDays(1);
        var slot = await slotsDb.Slots.FirstOrDefaultAsync(s => s.EventId == ev.Id && s.StartsAt == slotDate);
        if (slot == null)
        {
            slot = new Slot
            {
                Id = Guid.NewGuid(),
                EventId = ev.Id,
                GuideId = gid.Id,
                StartsAt = slotDate,
                Capacity = 5,
                BookedCount = 0,
                Status = SlotStatus.Active,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };
            slotsDb.Slots.Add(slot);
            await slotsDb.SaveChangesAsync();
        }

        Console.WriteLine("=== DEV SEED COMPLETED ===");
        Console.WriteLine($"Guide: gid (ID: {gid.Id})");
        Console.WriteLine($"Event: {ev.Title} (ID: {ev.Id})");
        Console.WriteLine($"Slot: {slot.StartsAt} (ID: {slot.Id})");
        Console.WriteLine("=========================");
    }
}
