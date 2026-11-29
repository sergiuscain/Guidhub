using MediatR;

namespace Guidhub.Modules.Geography.Application.Queries.ValidateGeography;

public sealed record ValidateGeographyQuery(
    Guid CountryId,
    Guid RegionId,
    Guid CityId,
    Guid LocationId
) : IRequest<Unit>;
