using MediatR;

namespace Guidhub.Modules.Geography.Application.Queries.Countries;

public sealed record CountryDto(Guid Id, string Name, string Code);

public sealed record GetCountriesQuery() : IRequest<List<CountryDto>>;
