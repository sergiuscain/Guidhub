using System.Security.Claims;
using Guidhub.Modules.Tours.Application.Events.Commands.CreateEvent;
using Guidhub.Modules.Tours.Application.Events.Commands.DeleteEvent;
using Guidhub.Modules.Tours.Application.Events.Commands.PublishEvent;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Guidhub.Modules.Tours.Api;

public static class ToursEndpoints
{
    public static IEndpointRouteBuilder MapToursEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/tours")
            .RequireAuthorization()
            .WithTags("Tours (Guide)");

        // Создание
        group.MapPost("/events", async (
            CreateEventRequest request,
            ClaimsPrincipal principal,
            IMediator mediator,
            CancellationToken ct) =>
        {
            var guideId = GetUserId(principal);
            var command = new CreateEventCommand(
                guideId, request.CountryId, request.RegionId, request.CityId,
                request.LocationId, request.Title, request.Description,
                request.Price, request.DeparturePoint, request.DurationMinutes, request.CoverPhotoUrl);

            var eventId = await mediator.Send(command, ct);
            return Results.Ok(new { eventId });
        });

        // Публикация
        group.MapPost("/events/{eventId:guid}/publish", async (
            Guid eventId,
            ClaimsPrincipal principal,
            IMediator mediator,
            CancellationToken ct) =>
        {
            var guideId = GetUserId(principal);
            await mediator.Send(new PublishEventCommand(eventId, guideId), ct);
            return Results.NoContent();
        });

        // Удаление (Soft-delete)
        group.MapDelete("/events/{eventId:guid}", async (
            Guid eventId,
            ClaimsPrincipal principal,
            IMediator mediator,
            CancellationToken ct) =>
        {
            var guideId = GetUserId(principal);
            await mediator.Send(new DeleteEventCommand(eventId, guideId), ct);
            return Results.NoContent();
        });

        return app;
    }

    private static Guid GetUserId(ClaimsPrincipal principal)
    {
        var userIdStr = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value
                     ?? principal.FindFirst("sub")?.Value;

        if (string.IsNullOrEmpty(userIdStr) || !Guid.TryParse(userIdStr, out var userId))
            throw new UnauthorizedAccessException("Invalid token.");

        return userId;
    }
}
