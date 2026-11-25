using Guidhub.Modules.Geography.Application.Common;
using Guidhub.Modules.Geography.Domain.Countries;
using MediatR;
using Microsoft.EntityFrameworkCore;

namespace Guidhub.Modules.Geography.Application.Commands.CreateCountry;

public sealed class CreateCountryHandler : IRequestHandler<CreateCountryCommand, Guid>
{
    private readonly IGeographyDbContext _db;

    public CreateCountryHandler(IGeographyDbContext db)
    {
        _db = db;
    }

    public async Task<Guid> Handle(CreateCountryCommand request, CancellationToken ct)
    {
        // 1. Валидация обязательных полей
        if (string.IsNullOrWhiteSpace(request.Name))
            throw new ArgumentException("Country name is required.");

        if (request.Name.Trim().Length > 128)
            throw new ArgumentException("Country name must not exceed 128 characters.");

        if (string.IsNullOrWhiteSpace(request.Code))
            throw new ArgumentException("Country code is required.");

        string code = request.Code.Trim().ToUpperInvariant();
        if (code.Length != 2)
            throw new ArgumentException("Country code must be exactly 2 characters (ISO 3166-1 alpha-2).");

        // 2. Проверка уникальности кода
        bool codeExists = await _db.Countries
            .AnyAsync(c => c.Code == code, ct);

        if (codeExists)
            throw new InvalidOperationException($"Country with code '{code}' already exists.");

        // 3. Создание
        Country country = new Country
        {
            Name = request.Name.Trim(),
            Code = code,
            IsActive = true
        };

        _db.Countries.Add(country);
        await _db.SaveChangesAsync(ct);

        return country.Id;
    }
}
