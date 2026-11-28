using Guidhub.Modules.Geography.Application.Common;
using Guidhub.Modules.Geography.Domain;
using Guidhub.Modules.Geography.Domain.Cities;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Geography.Application.Commands.CreateCity;

public sealed class CreateCityHandler : IRequestHandler<CreateCityCommand, Guid>
{
    private readonly IGeographyDbContext _db;

    public CreateCityHandler(IGeographyDbContext db)
    {
        _db = db;
    }

    public async Task<Guid> Handle(CreateCityCommand request, CancellationToken ct)
    {
        // 1. Валидация имени: от 2 до 128 символов
        if (string.IsNullOrWhiteSpace(request.Name))
            throw new ArgumentException("City name is required.");

        string name = request.Name.Trim();
        if (name.Length < 2 || name.Length > 128)
            throw new ArgumentException("City name must be between 2 and 128 characters.");

        // 2. Регион существует и активен
        bool regionExists = await _db.Regions.AnyAsync(r => r.Id == request.RegionId && r.IsActive, ct);
        if (!regionExists)
            throw new KeyNotFoundException("Region not found or inactive.");

        // 3. Нормализация и проверка дубля в рамках региона
        string normalizedName = GeographyNormalizer.Normalize(name);

        bool duplicate = await _db.Cities
    .AnyAsync(c => c.RegionId == request.RegionId && c.NormalizedName == normalizedName && c.IsActive, ct);

        if (duplicate)
            throw new InvalidOperationException("City with this name already exists in this region.");

        // 4. Создание
        DateTime now = DateTime.UtcNow;
        City city = new City
        {
            Id = Guid.NewGuid(),
            RegionId = request.RegionId,
            Name = name,
            NormalizedName = normalizedName,
            IsActive = true,
            CreatedAt = now,
            UpdatedAt = now
        };

        _db.Cities.Add(city);
        await _db.SaveChangesAsync(ct);

        return city.Id;
    }
}
