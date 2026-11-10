using System.Security.Claims;
using Guidhub.Modules.Accounts.Application.Guides.Commands.BecomeGuide;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Guidhub.Modules.Accounts.Api;

public static class GuideEndpoints
{
    public static IEndpointRouteBuilder MapGuideEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/guides")
            .RequireAuthorization()
            .WithTags("Guides");

        group.MapPost("/become", async (BecomeGuideDto dto, ClaimsPrincipal principal, IMediator mediator, CancellationToken ct) =>
        {
            // Берем ID строго из токена (куки)
            var userIdStr = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value
                         ?? principal.FindFirst("sub")?.Value;

            if (string.IsNullOrEmpty(userIdStr) || !Guid.TryParse(userIdStr, out var userId))
                return Results.Unauthorized();

            // Формируем команду. ID берем из токена, остальное из DTO.
            var command = new BecomeGuideCommand(userId, dto.Bio ?? string.Empty, dto.PaymentDetails ?? string.Empty);

            await mediator.Send(command, ct);

            return Results.Ok(new { message = "You are now a guide!" });
        });

        return app;
    }
}
