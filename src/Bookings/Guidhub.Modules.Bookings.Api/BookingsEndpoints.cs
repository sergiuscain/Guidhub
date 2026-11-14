using System.Security.Claims;
using Guidhub.Modules.Bookings.Application.Bookings.Commands.CreateBooking;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Guidhub.Modules.Bookings.Api;

public static class BookingsEndpoints
{
    public static IEndpointRouteBuilder MapBookingsEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/bookings")
            .RequireAuthorization()
            .WithTags("Bookings (Client)");

        group.MapPost("/", async (
            CreateBookingRequest request,
            ClaimsPrincipal principal,
            IMediator mediator,
            CancellationToken ct) =>
        {
            var clientUserId = GetUserId(principal);

            var command = new CreateBookingCommand(
                clientUserId,
                request.SlotId,
                request.EventId,
                request.GuideId,
                request.AdultsCount,
                request.ChildrenCount,
                request.Phone,
                request.Comment,
                request.Children
            );

            var bookingId = await mediator.Send(command, ct);
            return Results.Ok(new { bookingId });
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

public sealed record CreateBookingRequest(
    Guid SlotId,
    Guid EventId,
    Guid GuideId,
    int AdultsCount,
    int ChildrenCount,
    string Phone,
    string? Comment,
    List<ChildDto> Children
);
