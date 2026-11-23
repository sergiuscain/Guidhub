using Guidhub.Modules.Tours.Application.Events.Commands.CreateEvent;
using Guidhub.Modules.Tours.Application.Events.Commands.DeleteEvent;
using Guidhub.Modules.Tours.Application.Events.Commands.PublishEvent;
using Guidhub.Modules.Tours.Application.Events.Queries.GetAllMyEvents;
using Guidhub.Modules.Tours.Application.Events.Queries.GetGuideEvents;
using Guidhub.Modules.Tours.Application.Events.Queries.GetMyEvent;
using Guidhub.Modules.Tours.Application.Events.Queries.GetPublicEvent;
using Guidhub.Modules.Tours.Domain.Events;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using System.Security.Claims;

namespace Guidhub.Modules.Tours.Api;

public static class ToursEndpoints
{
    public static IEndpointRouteBuilder MapToursEndpoints(this IEndpointRouteBuilder app)
    {
        MapPublicEndpoints(app);
        MapSecuredEndpoints(app);
        return app;
    }

    private static void MapPublicEndpoints(IEndpointRouteBuilder app)
    {
        RouteGroupBuilder group = app.MapGroup("/api/v1/tours")
            .WithTags("Tours (Public)");

        group.MapGet("/guides/{guideId:guid}/events", async (Guid guideId, IMediator mediator, CancellationToken ct) =>
        {
            List<GuideEventShortDto> result = await mediator.Send(new GetGuideEventsQuery(guideId), ct);
            return Results.Ok(result);
        })
        .WithSummary("Получить все опубликованные мероприятия гида")
        .WithDescription("Возвращает список мероприятий (Published/Archived) для указанного гида.");

        group.MapGet("/events/{eventId:guid}", async (Guid eventId, IMediator mediator, CancellationToken ct) =>
        {
            try
            {
                PublicEventDto result = await mediator.Send(new GetPublicEventQuery(eventId), ct);
                return Results.Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return Results.NotFound(new { error = ex.Message });
            }
        })
        .WithSummary("Получить карточку мероприятия (публично)")
        .WithDescription("Возвращает полную информацию о мероприятии, если оно опубликовано.");
    }

    private static void MapSecuredEndpoints(IEndpointRouteBuilder app)
    {
        RouteGroupBuilder group = app.MapGroup("/api/v1/tours")
            .RequireAuthorization("NotBlocked")
            .WithTags("Tours (Guide)");

        group.MapGet("/events/my", async (ClaimsPrincipal principal, IMediator mediator, CancellationToken ct) =>
        {
            Guid guideId = GetUserId(principal);
            List<Event> result = await mediator.Send(new GetAllMyEventsQuery(guideId), ct);
            return Results.Ok(result);
        })
        .WithSummary("Получить все мои мероприятия")
        .WithDescription("Возвращает список всех мероприятий (включая черновики) текущего гида.");

        group.MapGet("/events/my/{eventId:guid}", async (Guid eventId, ClaimsPrincipal principal, IMediator mediator, CancellationToken ct) =>
        {
            Guid guideId = GetUserId(principal);
            Event result = await mediator.Send(new GetMyEventQuery(guideId, eventId), ct);
            return Results.Ok(result);
        })
        .WithSummary("Получить моё мероприятие по ID")
        .WithDescription("Возвращает детали мероприятия для редактирования. Доступно только владельцу.");

        group.MapPost("/events", async (
            CreateEventRequest request,
            ClaimsPrincipal principal,
            IMediator mediator,
            CancellationToken ct) =>
        {
            Guid guideId = GetUserId(principal);
            CreateEventCommand command = new CreateEventCommand(
                guideId, request.CountryId, request.RegionId, request.CityId,
                request.LocationId, request.Title, request.Description,
                request.Price, request.DeparturePoint, request.DurationExcursion, request.CoverPhotoUrl, request.PaymentType, request.PrepaymentAmount);

            Guid eventId = await mediator.Send(command, ct);
            return Results.Ok(new { eventId });
        })
        .WithSummary("Создать мероприятие")
        .WithDescription("Создает новое мероприятие в статусе Draft.");

        group.MapPost("/events/{eventId:guid}/publish", async (
            Guid eventId,
            ClaimsPrincipal principal,
            IMediator mediator,
            CancellationToken ct) =>
        {
            Guid guideId = GetUserId(principal);
            await mediator.Send(new PublishEventCommand(eventId, guideId), ct);
            return Results.NoContent();
        })
        .WithSummary("Опубликовать мероприятие")
        .WithDescription("Меняет статус мероприятия с Draft на Published.");

        group.MapDelete("/events/{eventId:guid}", async (
            Guid eventId,
            ClaimsPrincipal principal,
            IMediator mediator,
            CancellationToken ct) =>
        {
            Guid guideId = GetUserId(principal);
            await mediator.Send(new DeleteEventCommand(eventId, guideId), ct);
            return Results.NoContent();
        })
        .WithSummary("Удалить мероприятие")
        .WithDescription("Помечает мероприятие как удаленное (Soft-delete).");
    }

    private static Guid GetUserId(ClaimsPrincipal principal)
    {
        string? userIdStr = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value
                     ?? principal.FindFirst("sub")?.Value;

        if (string.IsNullOrEmpty(userIdStr) || !Guid.TryParse(userIdStr, out Guid userId))
            throw new UnauthorizedAccessException("Invalid token.");

        return userId;
    }
}
