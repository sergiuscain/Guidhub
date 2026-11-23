using Guidhub.Modules.Geography.Domain.Regions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Guidhub.Modules.Geography.Infrastructure.Persistence.Configurations;

public sealed class RegionConfiguration : IEntityTypeConfiguration<Region>
{
    public void Configure(EntityTypeBuilder<Region> builder)
    {
        builder.ToTable("regions");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(128).IsRequired();
        builder.Property(x => x.NormalizedName).HasMaxLength(128).IsRequired();

        builder.HasIndex(x => new { x.CountryId, x.NormalizedName }).IsUnique();
        // TODO: в проде удалить seed
        // SEED ДАННЫЕ (Регионы)
        builder.HasData(
            // —— Россия: популярные туристические регионы ——
            new Region { Id = 1, CountryId = 1, Name = "Крым", NormalizedName = "крым", CreatedAt = DateTime.UtcNow },
            new Region { Id = 7, CountryId = 1, Name = "Карелия", NormalizedName = "карелия", CreatedAt = DateTime.UtcNow },
            new Region { Id = 2, CountryId = 1, Name = "Дагестан", NormalizedName = "дагестан", CreatedAt = DateTime.UtcNow },
            new Region { Id = 6, CountryId = 1, Name = "Краснодарский край", NormalizedName = "краснодарский-край", CreatedAt = DateTime.UtcNow },
            new Region { Id = 4, CountryId = 1, Name = "Ленинградская область", NormalizedName = "ленинградская-область", CreatedAt = DateTime.UtcNow },
            new Region { Id = 3, CountryId = 1, Name = "Московская область", NormalizedName = "московская-область", CreatedAt = DateTime.UtcNow },
            new Region { Id = 5, CountryId = 1, Name = "Татарстан", NormalizedName = "татарстан", CreatedAt = DateTime.UtcNow },
            new Region { Id = 8, CountryId = 1, Name = "Ярославская область", NormalizedName = "ярославская-область", CreatedAt = DateTime.UtcNow },
            new Region { Id = 9, CountryId = 1, Name = "Владимирская область", NormalizedName = "владимирская-область", CreatedAt = DateTime.UtcNow },

            // —— Таиланд ——
            new Region { Id = 10, CountryId = 2, Name = "Пхукет", NormalizedName = "пхукет", CreatedAt = DateTime.UtcNow },

            // —— Турция ——
            new Region { Id = 11, CountryId = 3, Name = "Все регионы", NormalizedName = "все-регионы", CreatedAt = DateTime.UtcNow },

            // —— США ——
            new Region { Id = 12, CountryId = 4, Name = "Все регионы", NormalizedName = "все-регионы", CreatedAt = DateTime.UtcNow },

            // —— Египет ——
            new Region { Id = 13, CountryId = 5, Name = "Все регионы", NormalizedName = "все-регионы", CreatedAt = DateTime.UtcNow },

            // —— Китай ——
            new Region { Id = 14, CountryId = 6, Name = "Все регионы", NormalizedName = "все-регионы", CreatedAt = DateTime.UtcNow },

            // —— Вьетнам ——
            new Region { Id = 15, CountryId = 7, Name = "Все регионы", NormalizedName = "все-регионы", CreatedAt = DateTime.UtcNow },

            // —— ОАЭ ——
            new Region { Id = 16, CountryId = 8, Name = "Все регионы", NormalizedName = "все-регионы", CreatedAt = DateTime.UtcNow }
        );
    }
}
