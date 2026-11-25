using Guidhub.Modules.Geography.Application.Commands.CreateChangeRequest;
using Guidhub.Modules.Geography.Application.Commands.CreateLocation;
using Guidhub.Modules.Geography.Application.Queries.Cities;
using Guidhub.Modules.Geography.Application.Queries.Countries;
using Guidhub.Modules.Geography.Application.Queries.GetChangeRequests;
using Guidhub.Modules.Geography.Application.Queries.GetMyChangeRequests;
using Guidhub.Modules.Geography.Application.Queries.Locations;
using Guidhub.Modules.Geography.Application.Queries.Regions;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using System.Security.Claims;

namespace Guidhub.Modules.Geography.Api;

public static class GeographyEndpoints
{
    public static IEndpointRouteBuilder MapGeographyEndpoints(this IEndpointRouteBuilder app)
    {
        MapPublicEndpoints(app);
        MapSecuredEndpoints(app);
        return app;
    }

    private static void MapPublicEndpoints(IEndpointRouteBuilder app)
    {
        RouteGroupBuilder group = app.MapGroup("/api/v1/geography")
            .WithTags("Geography");

        group.MapGet("/countries", async (IMediator mediator, CancellationToken ct) =>
        {
            List<CountryDto> result = await mediator.Send(new GetCountriesQuery(), ct);
            return Results.Ok(result);
        })
        .WithSummary("Список стран")
        .WithDescription("Возвращает все активные страны.");

        group.MapGet("/countries/{countryId:Guid}/regions", async (Guid countryId, IMediator mediator, CancellationToken ct) =>
        {
            List<RegionDto> result = await mediator.Send(new GetRegionsByCountryQuery(countryId), ct);
            return Results.Ok(result);
        })
        .WithSummary("Регионы страны")
        .WithDescription("Возвращает активные регионы для указанной страны.");

        group.MapGet("/regions/{regionId:Guid}/cities", async (Guid regionId, IMediator mediator, CancellationToken ct) =>
        {
            List<CityDto> result = await mediator.Send(new GetCitiesByRegionQuery(regionId), ct);
            return Results.Ok(result);
        })
        .WithSummary("Города региона")
        .WithDescription("Возвращает активные города для указанного региона.");

        group.MapGet("/cities/{cityId:Guid}/locations", async (Guid cityId, IMediator mediator, CancellationToken ct) =>
        {
            List<LocationDto> result = await mediator.Send(new GetLocationsByCityQuery(cityId), ct);
            return Results.Ok(result);
        })
        .WithSummary("Локации города")
        .WithDescription("Возвращает активные локации (достопримечательности) для указанного города.");
    }

    private static void MapSecuredEndpoints(IEndpointRouteBuilder app)
    {
        RouteGroupBuilder securedGroup = app.MapGroup("/api/v1/geography")
            .RequireAuthorization("NotBlocked")
            .WithTags("Geography (Guide)");

        securedGroup.MapPost("/cities/{cityId:Guid}/locations", async (
            Guid cityId,
            CreateLocationRequest request,
            ClaimsPrincipal principal,
            IMediator mediator,
            CancellationToken ct) =>
        {
            string? userIdStr = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value
                            ?? principal.FindFirst("sub")?.Value;

            if (string.IsNullOrEmpty(userIdStr) || !Guid.TryParse(userIdStr, out Guid userId))
                return Results.Unauthorized();

            CreateLocationCommand command = new CreateLocationCommand(userId, cityId, request.Name, request.Description);
            Guid locationId = await mediator.Send(command, ct);

            return Results.Ok(new { locationId });
        })
        .WithSummary("Создать локацию")
        .WithDescription("Добавляет новую достопримечательность в указанный город. Только для авторизованных.");

        securedGroup.MapPost("/requests", async (
            CreateChangeRequestDto request,
            ClaimsPrincipal principal,
            IMediator mediator,
            CancellationToken ct) =>
        {
            string? userIdStr = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value
                            ?? principal.FindFirst("sub")?.Value;

            if (string.IsNullOrEmpty(userIdStr) || !Guid.TryParse(userIdStr, out Guid userId))
                return Results.Unauthorized();

            CreateChangeRequestCommand command = new CreateChangeRequestCommand(userId, request.RequestedText, request.Comment);
            Guid requestId = await mediator.Send(command, ct);

            return Results.Ok(new { requestId });
        })
        .WithSummary("Заявка на добавление в географию")
        .WithDescription("Пользователь пишет текст (например, 'Пхукет, Таиланд'), если нужного места нет в списке. Админ рассмотрит заявку вручную.");

        securedGroup.MapGet("/requests/my", async (
            ClaimsPrincipal principal,
            IMediator mediator,
            CancellationToken ct) =>
                {
                    string? userIdStr = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value
                                 ?? principal.FindFirst("sub")?.Value;

                    if (string.IsNullOrEmpty(userIdStr) || !Guid.TryParse(userIdStr, out Guid userId))
                        return Results.Unauthorized();

                    List<ChangeRequestDto> result = await mediator.Send(new GetMyChangeRequestsQuery(userId), ct);
                    return Results.Ok(result);
                })
        .WithSummary("Мои заявки на географию")
        .WithDescription("Возвращает список заявок, которые оставил текущий пользователь, и их статус (Pending, Approved, Rejected).");
    }
}
