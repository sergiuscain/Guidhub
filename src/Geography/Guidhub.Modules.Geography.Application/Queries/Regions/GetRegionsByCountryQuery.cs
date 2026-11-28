using MediatR;

namespace Guidhub.Modules.Geography.Application.Queries.Regions;

public sealed record RegionDto(Guid Id, Guid CountryId, string Name);

public sealed record GetRegionsByCountryQuery(Guid CountryId) : IRequest<List<RegionDto>>;
