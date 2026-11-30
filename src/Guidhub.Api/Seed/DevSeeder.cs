using Guidhub.Modules.Accounts.Domain.Guides;
using Guidhub.Modules.Accounts.Domain.Users;
using Guidhub.Modules.Accounts.Infrastructure.Persistence;
using Guidhub.Modules.Bookings.Domain.Bookings;
using Guidhub.Modules.Bookings.Infrastructure.Persistence;
using Guidhub.Modules.Geography.Domain;
using Guidhub.Modules.Geography.Domain.Cities;
using Guidhub.Modules.Geography.Domain.Countries;
using Guidhub.Modules.Geography.Domain.Locations;
using Guidhub.Modules.Geography.Domain.Regions;
using Guidhub.Modules.Geography.Infrastructure.Persistence;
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
        GeographyDbContext geographyDb = sp.GetRequiredService<GeographyDbContext>();
        ToursDbContext toursDb = sp.GetRequiredService<ToursDbContext>();
        SlotsDbContext slotsDb = sp.GetRequiredService<SlotsDbContext>();
        BookingsDbContext bookingsDb = sp.GetRequiredService<BookingsDbContext>();

        DateTime now = DateTime.UtcNow;

        // ============================================================
        // 1. ACCOUNTS: dev (гид + все роли), guide2 (гид), client1 (клиент)
        // ============================================================
        User? dev = await accountsDb.Users.FirstOrDefaultAsync(u => u.Username == "dev");
        if (dev == null)
        {
            dev = User.Create(9990001, null, "dev", "dev", "dev dev", "+79990000001");
            accountsDb.Users.Add(dev);
            accountsDb.UserRoles.Add(new UserRole { UserId = dev.Id, RoleId = 1, AssignedAt = now }); // User
            accountsDb.UserRoles.Add(new UserRole { UserId = dev.Id, RoleId = 2, AssignedAt = now }); // Guide
            accountsDb.UserRoles.Add(new UserRole { UserId = dev.Id, RoleId = 3, AssignedAt = now }); // Moderator
            accountsDb.UserRoles.Add(new UserRole { UserId = dev.Id, RoleId = 4, AssignedAt = now }); // Admin

            Guide devGuide = Guide.Create(dev.Id, "СБП: +79990000001", "Профессиональный dev");
            accountsDb.Guides.Add(devGuide);
            await accountsDb.SaveChangesAsync();
        }

        User? guide2 = await accountsDb.Users.FirstOrDefaultAsync(u => u.Username == "guide2");
        if (guide2 == null)
        {
            guide2 = User.Create(9990002, null, "guide2", "Guide", "Guide Two", "+79990000002");
            accountsDb.Users.Add(guide2);
            accountsDb.UserRoles.Add(new UserRole { UserId = guide2.Id, RoleId = 1, AssignedAt = now }); // User
            accountsDb.UserRoles.Add(new UserRole { UserId = guide2.Id, RoleId = 2, AssignedAt = now }); // Guide

            Guide guide2Profile = Guide.Create(guide2.Id, "СБП: +79990000002", "Второй тестовый гид");
            accountsDb.Guides.Add(guide2Profile);
            await accountsDb.SaveChangesAsync();
        }

        User? client1 = await accountsDb.Users.FirstOrDefaultAsync(u => u.Username == "client1");
        if (client1 == null)
        {
            client1 = User.Create(9990003, null, "client1", "Client", "Client One", "+79990000003");
            accountsDb.Users.Add(client1);
            accountsDb.UserRoles.Add(new UserRole { UserId = client1.Id, RoleId = 1, AssignedAt = now }); // User
            await accountsDb.SaveChangesAsync();
        }

        // ============================================================
        // 2. GEOGRAPHY: 1 страна, 1 регион, 2 города, 2 локации
        // ============================================================
        Country? thailand = await geographyDb.Countries.FirstOrDefaultAsync(c => c.Code == "TH");
        if (thailand == null)
        {
            thailand = new Country
            {
                Id = Guid.NewGuid(),
                Name = "Таиланд",
                Code = "TH",
                IsActive = true,
                CreatedAt = now,
                UpdatedAt = now
            };
            geographyDb.Countries.Add(thailand);
            await geographyDb.SaveChangesAsync();
        }

        Region? phuket = await geographyDb.Regions
            .FirstOrDefaultAsync(r => r.CountryId == thailand.Id && r.NormalizedName == "пхукет");
        if (phuket == null)
        {
            phuket = new Region
            {
                Id = Guid.NewGuid(),
                CountryId = thailand.Id,
                Name = "Пхукет",
                NormalizedName = GeographyNormalizer.Normalize("Пхукет"),
                IsActive = true,
                CreatedAt = now,
                UpdatedAt = now
            };
            geographyDb.Regions.Add(phuket);
            await geographyDb.SaveChangesAsync();
        }

        City? phuketCity = await geographyDb.Cities
            .FirstOrDefaultAsync(c => c.RegionId == phuket.Id && c.NormalizedName == "пхукетсити");
        if (phuketCity == null)
        {
            phuketCity = new City
            {
                Id = Guid.NewGuid(),
                RegionId = phuket.Id,
                Name = "Пхукет-Сити",
                NormalizedName = GeographyNormalizer.Normalize("Пхукет-Сити"),
                IsActive = true,
                CreatedAt = now,
                UpdatedAt = now
            };
            geographyDb.Cities.Add(phuketCity);
            await geographyDb.SaveChangesAsync();
        }

        City? patong = await geographyDb.Cities
            .FirstOrDefaultAsync(c => c.RegionId == phuket.Id && c.NormalizedName == "патонг");
        if (patong == null)
        {
            patong = new City
            {
                Id = Guid.NewGuid(),
                RegionId = phuket.Id,
                Name = "Патонг",
                NormalizedName = GeographyNormalizer.Normalize("Патонг"),
                IsActive = true,
                CreatedAt = now,
                UpdatedAt = now
            };
            geographyDb.Cities.Add(patong);
            await geographyDb.SaveChangesAsync();
        }

        Location? bigBuddha = await geographyDb.Locations
            .FirstOrDefaultAsync(l => l.CityId == phuketCity.Id && l.NormalizedName == "большойбудда");
        if (bigBuddha == null)
        {
            bigBuddha = new Location
            {
                Id = Guid.NewGuid(),
                CityId = phuketCity.Id,
                Name = "Большой Будда",
                NormalizedName = GeographyNormalizer.Normalize("Большой Будда"),
                Description = "Смотровая площадка с гигантской статуей Будды.",
                IsActive = true,
                CreatedAt = now,
                UpdatedAt = now
            };
            geographyDb.Locations.Add(bigBuddha);
            await geographyDb.SaveChangesAsync();
        }

        Location? patongBeach = await geographyDb.Locations
            .FirstOrDefaultAsync(l => l.CityId == patong.Id && l.NormalizedName == "пляжпатонг");
        if (patongBeach == null)
        {
            patongBeach = new Location
            {
                Id = Guid.NewGuid(),
                CityId = patong.Id,
                Name = "Пляж Патонг",
                NormalizedName = GeographyNormalizer.Normalize("Пляж Патонг"),
                Description = "Главный пляж Патонга.",
                IsActive = true,
                CreatedAt = now,
                UpdatedAt = now
            };
            geographyDb.Locations.Add(patongBeach);
            await geographyDb.SaveChangesAsync();
        }

        // ============================================================
        // 3. TOURS: по 1 событию на гида
        // ============================================================
        Event? devEvent = await toursDb.Events.FirstOrDefaultAsync(e => e.Title == "Обзорная экскурсия по Пхукету");
        if (devEvent == null)
        {
            devEvent = new Event
            {
                Id = Guid.NewGuid(),
                GuideId = dev.Id,
                CountryId = thailand.Id,
                RegionId = phuket.Id,
                CityId = phuketCity.Id,
                LocationId = bigBuddha.Id,
                Title = "Обзорная экскурсия по Пхукету",
                Description = "Посмотрим Большого Будду и главные виды острова.",
                Price = 1500m,
                Currency = "RUB",
                DeparturePoint = "Отель Patong Beach",
                DurationExcursion = "4 часа",
                CoverPhotoUrl = null,
                Status = EventStatus.Published,
                PaymentType = PaymentType.Full,
                PrepaymentAmount = null,
                CreatedAt = now,
                UpdatedAt = now
            };
            toursDb.Events.Add(devEvent);
            await toursDb.SaveChangesAsync();
        }

        Event? guide2Event = await toursDb.Events.FirstOrDefaultAsync(e => e.Title == "Закат на пляже Патонг");
        if (guide2Event == null)
        {
            guide2Event = new Event
            {
                Id = Guid.NewGuid(),
                GuideId = guide2.Id,
                CountryId = thailand.Id,
                RegionId = phuket.Id,
                CityId = patong.Id,
                LocationId = patongBeach.Id,
                Title = "Закат на пляже Патонг",
                Description = "Вечерняя прогулка по пляжу с историей Патонга.",
                Price = 800m,
                Currency = "RUB",
                DeparturePoint = "Пляж Патонг, центральный вход",
                DurationExcursion = "2 часа",
                CoverPhotoUrl = null,
                Status = EventStatus.Published,
                PaymentType = PaymentType.Prepayment,
                PrepaymentAmount = 300m,
                CreatedAt = now,
                UpdatedAt = now
            };
            toursDb.Events.Add(guide2Event);
            await toursDb.SaveChangesAsync();
        }

        // ============================================================
        // 4. SLOTS: по 1 слоту на событие (в будущем)
        // ============================================================
        Slot? devSlot = await slotsDb.Slots
            .FirstOrDefaultAsync(s => s.EventId == devEvent.Id && s.StartsAt == now.AddDays(3));
        if (devSlot == null)
        {
            devSlot = new Slot
            {
                Id = Guid.NewGuid(),
                EventId = devEvent.Id,
                GuideId = dev.Id,
                StartsAt = now.AddDays(3),
                Capacity = 10,
                BookedCount = 0,
                Status = SlotStatus.Active,
                CreatedAt = now,
                UpdatedAt = now
            };
            slotsDb.Slots.Add(devSlot);
            await slotsDb.SaveChangesAsync();
        }

        Slot? guide2Slot = await slotsDb.Slots
            .FirstOrDefaultAsync(s => s.EventId == guide2Event.Id && s.StartsAt == now.AddDays(5));
        if (guide2Slot == null)
        {
            guide2Slot = new Slot
            {
                Id = Guid.NewGuid(),
                EventId = guide2Event.Id,
                GuideId = guide2.Id,
                StartsAt = now.AddDays(5),
                Capacity = 8,
                BookedCount = 0,
                Status = SlotStatus.Active,
                CreatedAt = now,
                UpdatedAt = now
            };
            slotsDb.Slots.Add(guide2Slot);
            await slotsDb.SaveChangesAsync();
        }

        // ============================================================
        // 5. BOOKINGS: 3 брони (client1 и guide2 как клиент)
        // ============================================================
        bool hasBooking1 = await bookingsDb.Bookings
            .AnyAsync(b => b.SlotId == devSlot.Id && b.ClientUserId == client1.Id);
        if (!hasBooking1)
        {
            Booking booking1 = new Booking
            {
                Id = Guid.NewGuid(),
                SlotId = devSlot.Id,
                EventId = devEvent.Id,
                GuideId = dev.Id,
                ClientUserId = client1.Id,
                EventTitle = devEvent.Title,
                SlotStartTime = devSlot.StartsAt,
                AdultsCount = 2,
                ChildrenCount = 0,
                Phone = "+79990000003",
                Comment = "Хотим русскоязычного гида.",
                TotalPrice = devEvent.Price * 2,
                AmountToPay = devEvent.Price * 2,
                Status = BookingStatus.Requested,
                IsCancelled = false,
                CreatedAt = now,
                UpdatedAt = now
            };
            bookingsDb.Bookings.Add(booking1);
        }

        bool hasBooking2 = await bookingsDb.Bookings
            .AnyAsync(b => b.SlotId == devSlot.Id && b.ClientUserId == guide2.Id);
        if (!hasBooking2)
        {
            Booking booking2 = new Booking
            {
                Id = Guid.NewGuid(),
                SlotId = devSlot.Id,
                EventId = devEvent.Id,
                GuideId = dev.Id,
                ClientUserId = guide2.Id,
                EventTitle = devEvent.Title,
                SlotStartTime = devSlot.StartsAt,
                AdultsCount = 1,
                ChildrenCount = 1,
                Phone = "+79990000002",
                Comment = null,
                TotalPrice = devEvent.Price * 2,
                AmountToPay = devEvent.Price * 2,
                Status = BookingStatus.Approved,
                IsCancelled = false,
                CreatedAt = now,
                UpdatedAt = now
            };
            bookingsDb.Bookings.Add(booking2);
        }

        bool hasBooking3 = await bookingsDb.Bookings
            .AnyAsync(b => b.SlotId == guide2Slot.Id && b.ClientUserId == client1.Id);
        if (!hasBooking3)
        {
            Booking booking3 = new Booking
            {
                Id = Guid.NewGuid(),
                SlotId = guide2Slot.Id,
                EventId = guide2Event.Id,
                GuideId = guide2.Id,
                ClientUserId = client1.Id,
                EventTitle = guide2Event.Title,
                SlotStartTime = guide2Slot.StartsAt,
                AdultsCount = 1,
                ChildrenCount = 0,
                Phone = "+79990000003",
                Comment = "Один взрослый.",
                TotalPrice = guide2Event.Price,
                AmountToPay = guide2Event.PrepaymentAmount ?? 0,
                Status = BookingStatus.Cancelled,
                IsCancelled = true,
                CancelledAt = now,
                CancelledBy = CancelledBy.Client,
                CreatedAt = now,
                UpdatedAt = now
            };
            bookingsDb.Bookings.Add(booking3);
        }

        await bookingsDb.SaveChangesAsync();
    }
}
