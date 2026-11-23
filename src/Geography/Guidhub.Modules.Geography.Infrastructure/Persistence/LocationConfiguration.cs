using Guidhub.Modules.Geography.Domain.Locations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Guidhub.Modules.Geography.Infrastructure.Persistence.Configurations;

public sealed class LocationConfiguration : IEntityTypeConfiguration<Location>
{
    // Детерминированный Guid для seed-данных.
    // Стабилен между запусками, не ломает HasData и EnsureCreated.
    private static Guid SeedGuid(int n)
    {
        return Guid.Parse($"00000000-0000-0000-0000-{n:D12}");
    }

    // Фиксированная дата для seed-данных (чтобы модель была детерминированной).
    private static readonly DateTime SeedDate = new(2024, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public void Configure(EntityTypeBuilder<Location> builder)
    {
        builder.ToTable("locations");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(256).IsRequired();
        builder.Property(x => x.NormalizedName).HasMaxLength(256).IsRequired();
        builder.Property(x => x.Description).HasColumnType("text");

        // Частичный уникальный индекс (Postgres специфично, EF это поддерживает)
        builder.HasIndex(x => new { x.CityId, x.NormalizedName })
            .IsUnique()
            .HasFilter("\"IsActive\" = true");
        // TODO: в проде удалить seed
        // SEED ДАННЫЕ (Локации для тестов)
        builder.HasData(
            // —— Симферополь (CityId=1) ——
            new Location
            {
                Id = SeedGuid(1),
                CityId = 1,
                Name = "Парк Гагарина",
                NormalizedName = "парк-гагарина",
                Description = "Центральный парк Симферополя с аттракционами и прудом",
                IsActive = true,
                CreatedAt = SeedDate,
                UpdatedAt = SeedDate
            },
            new Location
            {
                Id = SeedGuid(2),
                CityId = 1,
                Name = "Набережная Салгир",
                NormalizedName = "набережная-салгир",
                Description = "Живописная набережная вдоль реки Салгир",
                IsActive = true,
                CreatedAt = SeedDate,
                UpdatedAt = SeedDate
            },

            // —— Ялта (CityId=2) ——
            new Location
            {
                Id = SeedGuid(3),
                CityId = 2,
                Name = "Набережная Ленина",
                NormalizedName = "набережная-ленина",
                Description = "Главная набережная Ялты с кафе и магазинами",
                IsActive = true,
                CreatedAt = SeedDate,
                UpdatedAt = SeedDate
            },
            new Location
            {
                Id = SeedGuid(4),
                CityId = 2,
                Name = "Ливадийский дворец",
                NormalizedName = "ливадийский-дворец",
                Description = "Бывшая южная резиденция российских императоров",
                IsActive = true,
                CreatedAt = SeedDate,
                UpdatedAt = SeedDate
            },

            // —— Москва (CityId=7) ——
            new Location
            {
                Id = SeedGuid(5),
                CityId = 7,
                Name = "Красная площадь",
                NormalizedName = "красная-площадь",
                Description = "Главная площадь Москвы и России",
                IsActive = true,
                CreatedAt = SeedDate,
                UpdatedAt = SeedDate
            },
            new Location
            {
                Id = SeedGuid(6),
                CityId = 7,
                Name = "Парк Горького",
                NormalizedName = "парк-горького",
                Description = "Центральный парк культуры и отдыха имени Горького",
                IsActive = true,
                CreatedAt = SeedDate,
                UpdatedAt = SeedDate
            },

            // —— Санкт-Петербург (CityId=9) ——
            new Location
            {
                Id = SeedGuid(7),
                CityId = 9,
                Name = "Дворцовая площадь",
                NormalizedName = "дворцовая-площадь",
                Description = "Главная площадь Санкт-Петербурга перед Зимним дворцом",
                IsActive = true,
                CreatedAt = SeedDate,
                UpdatedAt = SeedDate
            },
            new Location
            {
                Id = SeedGuid(8),
                CityId = 9,
                Name = "Петропавловская крепость",
                NormalizedName = "петропавловская-крепость",
                Description = "Историческая крепость на Заячьем острове",
                IsActive = true,
                CreatedAt = SeedDate,
                UpdatedAt = SeedDate
            },

            // —— Казань (CityId=11) ——
            new Location
            {
                Id = SeedGuid(9),
                CityId = 11,
                Name = "Казанский Кремль",
                NormalizedName = "казанский-кремль",
                Description = "Историческая крепость и главная достопримечательность Казани",
                IsActive = true,
                CreatedAt = SeedDate,
                UpdatedAt = SeedDate
            },

            // —— Сочи (CityId=13) ——
            new Location
            {
                Id = SeedGuid(10),
                CityId = 13,
                Name = "Олимпийский парк",
                NormalizedName = "олимпийский-парк",
                Description = "Парк, построенный к зимним Олимпийским играм 2014 года",
                IsActive = true,
                CreatedAt = SeedDate,
                UpdatedAt = SeedDate
            },

            // —— Пхукет (CityId=22) ——
            new Location
            {
                Id = SeedGuid(11),
                CityId = 22,
                Name = "Пляж Патонг",
                NormalizedName = "пляж-патонг",
                Description = "Самый известный и оживлённый пляж Пхукета",
                IsActive = true,
                CreatedAt = SeedDate,
                UpdatedAt = SeedDate
            },

            // —— Дубай (CityId=35) ——
            new Location
            {
                Id = SeedGuid(12),
                CityId = 35,
                Name = "Бурдж-Халифа",
                NormalizedName = "бурдж-халифа",
                Description = "Самый высокий небоскрёб в мире (828 м)",
                IsActive = true,
                CreatedAt = SeedDate,
                UpdatedAt = SeedDate
            },
            new Location
            {
                Id = SeedGuid(13),
                CityId = 35,
                Name = "Дубай Молл",
                NormalizedName = "дубай-молл",
                Description = "Крупнейший торгово-развлекательный центр в мире",
                IsActive = true,
                CreatedAt = SeedDate,
                UpdatedAt = SeedDate
            },

            // —— Анталья (CityId=23) ——
            new Location
            {
                Id = SeedGuid(14),
                CityId = 23,
                Name = "Старый город Калеичи",
                NormalizedName = "старый-город-калеичи",
                Description = "Исторический центр Антальи с узкими улочками",
                IsActive = true,
                CreatedAt = SeedDate,
                UpdatedAt = SeedDate
            },

            // —— Стамбул (CityId=24) ——
            new Location
            {
                Id = SeedGuid(15),
                CityId = 24,
                Name = "Собор Святой Софии",
                NormalizedName = "собор-святой-софии",
                Description = "Бывший патриарший православный собор, затем мечеть, ныне музей",
                IsActive = true,
                CreatedAt = SeedDate,
                UpdatedAt = SeedDate
            }
        );
    }
}
