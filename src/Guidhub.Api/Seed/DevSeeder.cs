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
        using IServiceScope scope = services.CreateScope();
        IServiceProvider sp = scope.ServiceProvider;

        AccountsDbContext accountsDb = sp.GetRequiredService<AccountsDbContext>();
        ToursDbContext toursDb = sp.GetRequiredService<ToursDbContext>();
        SlotsDbContext slotsDb = sp.GetRequiredService<SlotsDbContext>();

        // 1. Создаем гида (если еще нет)
        User? gid = await accountsDb.Users.FirstOrDefaultAsync(u => u.Username == "gid");
        if (gid == null)
        {
            gid = User.Create(9990001, null, "gid", "Гид", "Гид Гид", "+79990000001");
            accountsDb.Users.Add(gid);
            accountsDb.UserRoles.Add(new UserRole { UserId = gid.Id, RoleId = 1, AssignedAt = DateTime.UtcNow }); // User
            accountsDb.UserRoles.Add(new UserRole { UserId = gid.Id, RoleId = 2, AssignedAt = DateTime.UtcNow }); // Guide
            accountsDb.UserRoles.Add(new UserRole { UserId = gid.Id, RoleId = 3, AssignedAt = DateTime.UtcNow }); // Guide
            accountsDb.UserRoles.Add(new UserRole { UserId = gid.Id, RoleId = 4, AssignedAt = DateTime.UtcNow }); // Guide

            Guide guide = Guide.Create(gid.Id, "СБП: +79990000001");
            guide.UpdateBio("Профессиональный гид");
            accountsDb.Guides.Add(guide);
        }
        User? mod = await accountsDb.Users.FirstOrDefaultAsync(u => u.Username == "mod");
        if (mod == null)
        {
            mod = User.Create(9990004, null, "mod", "Модератор", "Модератор Модератор", "+79990000001");
            accountsDb.Users.Add(mod);
            accountsDb.UserRoles.Add(new UserRole { UserId = mod.Id, RoleId = 1, AssignedAt = DateTime.UtcNow }); // User
            accountsDb.UserRoles.Add(new UserRole { UserId = mod.Id, RoleId = 3, AssignedAt = DateTime.UtcNow }); // Guide

            Guide guide = Guide.Create(mod.Id, "СБП: +79990000001");
            guide.UpdateBio("Профессиональный гид");
            accountsDb.Guides.Add(guide);
        }

        // 2. Создаем двух клиентов
        User? cl1 = await accountsDb.Users.FirstOrDefaultAsync(u => u.Username == "cl1");
        if (cl1 == null)
        {
            cl1 = User.Create(9990002, null, "cl1", "Клиент", "Клиент Один", "+79990000002");
            accountsDb.Users.Add(cl1);
            accountsDb.UserRoles.Add(new UserRole { UserId = cl1.Id, RoleId = 1, AssignedAt = DateTime.UtcNow });
        }

        User? cl2 = await accountsDb.Users.FirstOrDefaultAsync(u => u.Username == "cl2");
        if (cl2 == null)
        {
            cl2 = User.Create(9990003, null, "cl2", "Клиент", "Клиент Два", "+79990000003");
            accountsDb.Users.Add(cl2);
            accountsDb.UserRoles.Add(new UserRole { UserId = cl2.Id, RoleId = 1, AssignedAt = DateTime.UtcNow });
        }

        await accountsDb.SaveChangesAsync();

        // 3. Создаем три мероприятия (если у гида еще нет мероприятий)
        List<Event> existingEvents = await toursDb.Events
            .Where(e => e.GuideId == gid.Id)
            .ToListAsync();

        List<Event> eventsToCreate = new List<Event>();

        if (existingEvents.Count == 0)
        {
            // Мероприятие 1: Prepayment (30% от стоимости)
            Event evPrepayment = new Event
            {
                Id = Guid.NewGuid(),
                GuideId = gid.Id,
                CountryId = 1,
                RegionId = 1,
                CityId = 1,
                LocationId = Guid.NewGuid(),
                Title = "Тестовая экскурсия по городу (предоплата)",
                Description = "Тестовое мероприятие с предоплатой 30%.",
                Price = 1500,
                Currency = "RUB",
                DeparturePoint = "Центральная площадь",
                DurationExcursion = "9 часов",
                Status = EventStatus.Published,
                PaymentType = PaymentType.Prepayment,
                PrepaymentAmount = 1500 * 0.30m, // 30% от стоимости
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            // Мероприятие 2: Full (полная оплата)
            Event evFull = new Event
            {
                Id = Guid.NewGuid(),
                GuideId = gid.Id,
                CountryId = 1,
                RegionId = 1,
                CityId = 1,
                LocationId = Guid.NewGuid(),
                Title = "Тестовая экскурсия по городу (полная оплата)",
                Description = "Тестовое мероприятие с полной оплатой.",
                Price = 2000,
                Currency = "RUB",
                DeparturePoint = "Центральная площадь",
                DurationExcursion = "9 часов",
                Status = EventStatus.Published,
                PaymentType = PaymentType.Full,
                PrepaymentAmount = 0,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            // Мероприятие 3: PaidLocally (оплата на месте)
            Event evPaidLocally = new Event
            {
                Id = Guid.NewGuid(),
                GuideId = gid.Id,
                CountryId = 1,
                RegionId = 1,
                CityId = 1,
                LocationId = Guid.NewGuid(),
                Title = "Тестовая экскурсия по городу (оплата на месте)",
                Description = "Тестовое мероприятие с оплатой на месте.",
                Price = 1800,
                Currency = "RUB",
                DeparturePoint = "Центральная площадь",
                DurationExcursion = "9 часов",
                Status = EventStatus.Published,
                PaymentType = PaymentType.PaidLocally,
                PrepaymentAmount = 0,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            eventsToCreate.AddRange(new[] { evPrepayment, evFull, evPaidLocally });
            toursDb.Events.AddRange(eventsToCreate);
            await toursDb.SaveChangesAsync();
        }
        else
        {
            eventsToCreate.AddRange(existingEvents);
        }

        // 4. Создаем слот на завтра для каждого мероприятия (если его еще нет)
        DateTime slotDate = DateTime.UtcNow.AddDays(1);

        foreach (Event ev in eventsToCreate)
        {
            Slot? slot = await slotsDb.Slots
                .FirstOrDefaultAsync(s => s.EventId == ev.Id && s.StartsAt == slotDate);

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

            Console.WriteLine($"Event: {ev.Title} (ID: {ev.Id}, PaymentType: {ev.PaymentType}, PrepaymentAmount: {ev.PrepaymentAmount})");
            Console.WriteLine($"Slot: {slot.StartsAt} (ID: {slot.Id})");
        }

        Console.WriteLine("=== DEV SEED COMPLETED ===");
        Console.WriteLine($"Guide: gid (ID: {gid.Id})");
        Console.WriteLine("=========================");
    }
}
