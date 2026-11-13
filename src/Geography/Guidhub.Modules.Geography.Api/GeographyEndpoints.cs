using Guidhub.Modules.Geography.Application.Queries.Cities;
using Guidhub.Modules.Geography.Application.Queries.Countries;
using Guidhub.Modules.Geography.Application.Queries.Locations;
using Guidhub.Modules.Geography.Application.Queries.Regions;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Guidhub.Modules.Geography.Api;

public static class GeographyEndpoints
{
    public static IEndpointRouteBuilder MapGeographyEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/geography")
            .WithTags("Geography");

        // Без RequireAuthorization()

        group.MapGet("/countries", async (IMediator mediator, CancellationToken ct) =>
        {
            var result = await mediator.Send(new GetCountriesQuery(), ct);
            return Results.Ok(result);
        });

        group.MapGet("/countries/{countryId:int}/regions", async (int countryId, IMediator mediator, CancellationToken ct) =>
        {
            var result = await mediator.Send(new GetRegionsByCountryQuery(countryId), ct);
            return Results.Ok(result);
        });

        group.MapGet("/regions/{regionId:int}/cities", async (int regionId, IMediator mediator, CancellationToken ct) =>
        {
            var result = await mediator.Send(new GetCitiesByRegionQuery(regionId), ct);
            return Results.Ok(result);
        });

        group.MapGet("/cities/{cityId:int}/locations", async (int cityId, IMediator mediator, CancellationToken ct) =>
        {
            var result = await mediator.Send(new GetLocationsByCityQuery(cityId), ct);
            return Results.Ok(result);
        });

        return app;
    }
}
