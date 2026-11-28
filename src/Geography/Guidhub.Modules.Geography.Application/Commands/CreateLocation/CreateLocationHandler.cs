using Guidhub.Modules.Geography.Application.Common;
using Guidhub.Modules.Geography.Domain;
using Guidhub.Modules.Geography.Domain.Locations;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Geography.Application.Commands.CreateLocation;

public sealed class CreateLocationHandler : IRequestHandler<CreateLocationCommand, Guid>
{
    private readonly IGeographyDbContext _db;

    public CreateLocationHandler(IGeographyDbContext db)
    {
        _db = db;
    }

    public async Task<Guid> Handle(CreateLocationCommand request, CancellationToken ct)
    {
        // 1. Валидация имени: от 5 до 25 символов
        if (string.IsNullOrWhiteSpace(request.Name))
            throw new ArgumentException("Location name is required.");

        string name = request.Name.Trim();
        if (name.Length < 5 || name.Length > 25)
            throw new ArgumentException("Location name must be between 5 and 25 characters.");

        // 2. Валидация описания: 0..2000 символов (опционально)
        string? description = request.Description?.Trim();
        if (description is { Length: > 2000 })
            throw new ArgumentException("Location description must not exceed 2000 characters.");

        // 3. Город существует и активен
        bool cityExists = await _db.Cities.AnyAsync(c => c.Id == request.CityId && c.IsActive, ct);
        if (!cityExists)
            throw new KeyNotFoundException("City not found or inactive.");

        // 4. Нормализация и проверка дубля в городе
        string normalizedName = GeographyNormalizer.Normalize(name);

        bool duplicate = await _db.Locations
            .AnyAsync(l => l.CityId == request.CityId && l.NormalizedName == normalizedName && l.IsActive, ct);

        if (duplicate)
            throw new InvalidOperationException("Location with this name already exists in this city.");

        // 5. Создание
        DateTime now = DateTime.UtcNow;
        Location location = new Location
        {
            Id = Guid.NewGuid(),
            CityId = request.CityId,
            Name = name,
            NormalizedName = normalizedName,
            Description = string.IsNullOrWhiteSpace(description) ? null : description,
            IsActive = true,
            CreatedAt = now,
            UpdatedAt = now
        };

        _db.Locations.Add(location);
        await _db.SaveChangesAsync(ct);

        return location.Id;
    }
}
