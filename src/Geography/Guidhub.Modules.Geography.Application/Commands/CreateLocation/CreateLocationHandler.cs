using Guidhub.Modules.Geography.Application.Common;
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
        // 1. Проверяем, существует ли город
        bool cityExists = await _db.Cities.AnyAsync(c => c.Id == request.CityId && c.IsActive, ct);
        if (!cityExists)
            throw new InvalidOperationException("City not found or inactive.");

        // 2. Нормализуем имя для поиска дублей (lowercase, без пробелов)
        string normalizedName = request.Name.ToLowerInvariant().Replace(" ", "");

        // 3. Проверяем на дубликат в этом городе
        bool duplicate = await _db.Locations
            .AnyAsync(l => l.CityId == request.CityId && l.NormalizedName == normalizedName && l.IsActive, ct);

        if (duplicate)
            throw new InvalidOperationException("Location with this name already exists in this city.");

        // 4. Создаем локацию
        Location location = new Location
        {
            Id = Guid.NewGuid(),
            CityId = request.CityId,
            Name = request.Name,
            NormalizedName = normalizedName,
            Description = request.Description,
            CreatedByUserId = request.UserId,
            IsActive = true,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _db.Locations.Add(location);
        await _db.SaveChangesAsync(ct);

        return location.Id;
    }
}
