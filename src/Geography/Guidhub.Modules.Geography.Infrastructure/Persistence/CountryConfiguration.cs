using Guidhub.Modules.Geography.Domain.Countries;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Guidhub.Modules.Geography.Infrastructure.Persistence.Configurations;

public sealed class CountryConfiguration : IEntityTypeConfiguration<Country>
{
    public void Configure(EntityTypeBuilder<Country> builder)
    {
        builder.ToTable("countries");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(128).IsRequired();
        builder.Property(x => x.Code).HasMaxLength(2).IsRequired();
        builder.HasIndex(x => x.Code).IsUnique();
        // TODO: в проде удалить seed
        // SEED ДАННЫЕ (Страны)
        // Самые популярные направления для российских туристов (по данным АТОР за 9 мес. 2026)
        builder.HasData(
            new Country { Id = 1, Name = "Россия", Code = "RU", IsActive = true },
            new Country { Id = 2, Name = "Таиланд", Code = "TH", IsActive = true },
            new Country { Id = 3, Name = "Турция", Code = "TR", IsActive = true },
            new Country { Id = 4, Name = "США", Code = "US", IsActive = true },
            new Country { Id = 5, Name = "Египет", Code = "EG", IsActive = true },
            new Country { Id = 6, Name = "Китай", Code = "CN", IsActive = true },
            new Country { Id = 7, Name = "Вьетнам", Code = "VN", IsActive = true },
            new Country { Id = 8, Name = "ОАЭ", Code = "AE", IsActive = true }
        );
    }
}
