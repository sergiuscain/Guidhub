using Guidhub.Modules.Accounts.Application.Guides.Commands.BecomeGuide;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using System.Security.Claims;

namespace Guidhub.Modules.Accounts.Api;

public static class GuideEndpoints
{
    public static IEndpointRouteBuilder MapGuideEndpoints(this IEndpointRouteBuilder app)
    {
        RouteGroupBuilder group = app.MapGroup("/api/v1/guides")
            .RequireAuthorization("NotBlocked")
            .WithTags("Guides");

        group.MapPost("/become", async (BecomeGuideDto dto, ClaimsPrincipal principal, IMediator mediator, CancellationToken ct) =>
        {
            string? userIdStr = principal.FindFirst(ClaimTypes.NameIdentifier)?.Value
                         ?? principal.FindFirst("sub")?.Value;

            if (string.IsNullOrEmpty(userIdStr) || !Guid.TryParse(userIdStr, out Guid userId))
                return Results.Unauthorized();

            BecomeGuideCommand command = new BecomeGuideCommand(userId, dto.Bio ?? string.Empty, dto.PaymentDetails ?? string.Empty);
            await mediator.Send(command, ct);

            return Results.Ok(new { message = "You are now a guide!" });
        })
        .WithSummary("Стать гидом")
        .WithDescription("Создает профиль гида и выдает соответствующую роль.");

        return app;
    }
}
