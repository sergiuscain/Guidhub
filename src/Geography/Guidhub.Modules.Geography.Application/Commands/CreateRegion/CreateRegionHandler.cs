using Guidhub.Modules.Geography.Application.Common;
using Guidhub.Modules.Geography.Domain;
using Guidhub.Modules.Geography.Domain.Regions;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Geography.Application.Commands.CreateRegion;

public sealed class CreateRegionHandler : IRequestHandler<CreateRegionCommand, Guid>
{
    private readonly IGeographyDbContext _db;

    public CreateRegionHandler(IGeographyDbContext db)
    {
        _db = db;
    }

    public async Task<Guid> Handle(CreateRegionCommand request, CancellationToken ct)
    {
        // 1. Валидация имени: от 2 до 128 символов
        if (string.IsNullOrWhiteSpace(request.Name))
            throw new ArgumentException("Region name is required.");

        string name = request.Name.Trim();
        if (name.Length < 2 || name.Length > 128)
            throw new ArgumentException("Region name must be between 2 and 128 characters.");

        // 2. Страна существует
        bool countryExists = await _db.Countries.AnyAsync(c => c.Id == request.CountryId, ct);
        if (!countryExists)
            throw new KeyNotFoundException("Country not found.");

        // 3. Нормализация и проверка дубля в рамках страны
        string normalizedName = GeographyNormalizer.Normalize(name);

        bool duplicate = await _db.Regions
            .AnyAsync(r => r.CountryId == request.CountryId && r.NormalizedName == normalizedName && r.IsActive, ct);

        if (duplicate)
            throw new InvalidOperationException("Region with this name already exists in this country.");

        // 4. Создание
        DateTime now = DateTime.UtcNow;
        Region region = new Region
        {
            Id = Guid.NewGuid(),
            CountryId = request.CountryId,
            Name = name,
            NormalizedName = normalizedName,
            IsActive = true,
            CreatedAt = now,
            UpdatedAt = now
        };

        _db.Regions.Add(region);
        await _db.SaveChangesAsync(ct);

        return region.Id;
    }
}
