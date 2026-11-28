using MediatR;

namespace Guidhub.Modules.Geography.Application.Queries.Cities;

public sealed record CityDto(Guid Id, Guid RegionId, string Name);

public sealed record GetCitiesByRegionQuery(Guid RegionId) : IRequest<List<CityDto>>;
