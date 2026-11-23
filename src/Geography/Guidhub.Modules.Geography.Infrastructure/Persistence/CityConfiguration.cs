using Guidhub.Modules.Geography.Domain.Cities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Guidhub.Modules.Geography.Infrastructure.Persistence.Configurations;

public sealed class CityConfiguration : IEntityTypeConfiguration<City>
{
    public void Configure(EntityTypeBuilder<City> builder)
    {
        builder.ToTable("cities");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(128).IsRequired();
        builder.Property(x => x.NormalizedName).HasMaxLength(128).IsRequired();

        builder.HasIndex(x => new { x.RegionId, x.NormalizedName }).IsUnique();
        // TODO: в проде удалить seed
        // SEED ДАННЫЕ (Города)
        builder.HasData(
            // —— Россия: Крым (RegionId=1) ——
            new City { Id = 1, RegionId = 1, Name = "Симферополь", NormalizedName = "симферополь", CreatedAt = DateTime.UtcNow },
            new City { Id = 2, RegionId = 1, Name = "Ялта", NormalizedName = "ялта", CreatedAt = DateTime.UtcNow },
            new City { Id = 3, RegionId = 1, Name = "Севастополь", NormalizedName = "севастополь", CreatedAt = DateTime.UtcNow },

            // —— Россия: Дагестан (RegionId=2) ——
            new City { Id = 4, RegionId = 2, Name = "Махачкала", NormalizedName = "махачкала", CreatedAt = DateTime.UtcNow },
            new City { Id = 5, RegionId = 2, Name = "Каспийск", NormalizedName = "каспийск", CreatedAt = DateTime.UtcNow },
            new City { Id = 6, RegionId = 2, Name = "Дербент", NormalizedName = "дербент", CreatedAt = DateTime.UtcNow },

            // —— Россия: Московская область (RegionId=3) ——
            new City { Id = 7, RegionId = 3, Name = "Москва", NormalizedName = "москва", CreatedAt = DateTime.UtcNow },
            new City { Id = 8, RegionId = 3, Name = "Красногорск", NormalizedName = "красногорск", CreatedAt = DateTime.UtcNow },

            // —— Россия: Ленинградская область (RegionId=4) ——
            new City { Id = 9, RegionId = 4, Name = "Санкт-Петербург", NormalizedName = "санкт-петербург", CreatedAt = DateTime.UtcNow },
            new City { Id = 10, RegionId = 4, Name = "Гатчина", NormalizedName = "гатчина", CreatedAt = DateTime.UtcNow },

            // —— Россия: Татарстан (RegionId=5) ——
            new City { Id = 11, RegionId = 5, Name = "Казань", NormalizedName = "казань", CreatedAt = DateTime.UtcNow },

            // —— Россия: Краснодарский край (RegionId=6) ——
            new City { Id = 12, RegionId = 6, Name = "Краснодар", NormalizedName = "краснодар", CreatedAt = DateTime.UtcNow },
            new City { Id = 13, RegionId = 6, Name = "Сочи", NormalizedName = "сочи", CreatedAt = DateTime.UtcNow },
            new City { Id = 14, RegionId = 6, Name = "Анапа", NormalizedName = "анапа", CreatedAt = DateTime.UtcNow },

            // —— Россия: Карелия (RegionId=7) ——
            new City { Id = 15, RegionId = 7, Name = "Петрозаводск", NormalizedName = "петрозаводск", CreatedAt = DateTime.UtcNow },
            new City { Id = 16, RegionId = 7, Name = "Сортавала", NormalizedName = "сортавала", CreatedAt = DateTime.UtcNow },

            // —— Россия: Ярославская область (RegionId=8) ——
            new City { Id = 17, RegionId = 8, Name = "Ярославль", NormalizedName = "ярославль", CreatedAt = DateTime.UtcNow },
            new City { Id = 18, RegionId = 8, Name = "Переславль-Залесский", NormalizedName = "переславль-залесский", CreatedAt = DateTime.UtcNow },
            new City { Id = 19, RegionId = 8, Name = "Ростов Великий", NormalizedName = "ростов-великий", CreatedAt = DateTime.UtcNow },

            // —— Россия: Владимирская область (RegionId=9) ——
            new City { Id = 20, RegionId = 9, Name = "Владимир", NormalizedName = "владимир", CreatedAt = DateTime.UtcNow },
            new City { Id = 21, RegionId = 9, Name = "Суздаль", NormalizedName = "суздаль", CreatedAt = DateTime.UtcNow },

            // —— Таиланд: Пхукет (RegionId=10) ——
            new City { Id = 22, RegionId = 10, Name = "Пхукет", NormalizedName = "пхукет", CreatedAt = DateTime.UtcNow },

            // —— Турция: Все регионы (RegionId=11) ——
            new City { Id = 23, RegionId = 11, Name = "Анталья", NormalizedName = "анталья", CreatedAt = DateTime.UtcNow },
            new City { Id = 24, RegionId = 11, Name = "Стамбул", NormalizedName = "стамбул", CreatedAt = DateTime.UtcNow },

            // —— США: Все регионы (RegionId=12) ——
            new City { Id = 25, RegionId = 12, Name = "Нью-Йорк", NormalizedName = "нью-йорк", CreatedAt = DateTime.UtcNow },
            new City { Id = 26, RegionId = 12, Name = "Лос-Анджелес", NormalizedName = "лос-анджелес", CreatedAt = DateTime.UtcNow },

            // —— Египет: Все регионы (RegionId=13) ——
            new City { Id = 27, RegionId = 13, Name = "Хургада", NormalizedName = "хургада", CreatedAt = DateTime.UtcNow },
            new City { Id = 28, RegionId = 13, Name = "Шарм-эль-Шейх", NormalizedName = "шарм-эль-шейх", CreatedAt = DateTime.UtcNow },

            // —— Китай: Все регионы (RegionId=14) ——
            new City { Id = 29, RegionId = 14, Name = "Пекин", NormalizedName = "пекин", CreatedAt = DateTime.UtcNow },
            new City { Id = 30, RegionId = 14, Name = "Шанхай", NormalizedName = "шанхай", CreatedAt = DateTime.UtcNow },
            new City { Id = 31, RegionId = 14, Name = "Санья", NormalizedName = "санья", CreatedAt = DateTime.UtcNow },

            // —— Вьетнам: Все регионы (RegionId=15) ——
            new City { Id = 32, RegionId = 15, Name = "Нячанг", NormalizedName = "нячанг", CreatedAt = DateTime.UtcNow },
            new City { Id = 33, RegionId = 15, Name = "Фукуок", NormalizedName = "фукуок", CreatedAt = DateTime.UtcNow },
            new City { Id = 34, RegionId = 15, Name = "Дананг", NormalizedName = "дананг", CreatedAt = DateTime.UtcNow },

            // —— ОАЭ: Все регионы (RegionId=16) ——
            new City { Id = 35, RegionId = 16, Name = "Дубай", NormalizedName = "дубай", CreatedAt = DateTime.UtcNow },
            new City { Id = 36, RegionId = 16, Name = "Абу-Даби", NormalizedName = "абу-даби", CreatedAt = DateTime.UtcNow }
        );
    }
}
