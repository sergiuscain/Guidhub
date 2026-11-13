using MediatR;

namespace Guidhub.Modules.Geography.Application.Queries.Cities;

public sealed record CityDto(int Id, string Name);

public sealed record GetCitiesByRegionQuery(int RegionId) : IRequest<List<CityDto>>;
