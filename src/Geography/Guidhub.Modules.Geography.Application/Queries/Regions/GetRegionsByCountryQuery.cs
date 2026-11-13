using MediatR;

namespace Guidhub.Modules.Geography.Application.Queries.Regions;

public sealed record RegionDto(int Id, string Name);

public sealed record GetRegionsByCountryQuery(int CountryId) : IRequest<List<RegionDto>>;
