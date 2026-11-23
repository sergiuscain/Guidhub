using Guidhub.Modules.Accounts.Application.Guides.Queries.GetPublicGuideProfile;
using Guidhub.Modules.Accounts.Application.Users.Queries.GetPublicProfile;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Guidhub.Modules.Accounts.Api;

public static class PublicEndpoints
{
    public static IEndpointRouteBuilder MapPublicEndpoints(this IEndpointRouteBuilder app)
    {
        RouteGroupBuilder group = app.MapGroup("/api/v1/public")
            .WithTags("Public Profiles");

        group.MapGet("/users/{username}", async (string username, IMediator mediator, CancellationToken ct) =>
        {
            try
            {
                PublicProfileDto result = await mediator.Send(new GetPublicProfileQuery(username), ct);
                return Results.Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return Results.NotFound(new { error = ex.Message });
            }
        })
        .WithSummary("Получить публичный профиль пользователя")
        .WithDescription("Возвращает профиль по username, если он не скрыт настройками приватности.");

        group.MapGet("/guides/{username}", async (string username, IMediator mediator, CancellationToken ct) =>
        {
            try
            {
                PublicGuideProfileDto result = await mediator.Send(new GetPublicGuideProfileQuery(username), ct);
                return Results.Ok(result);
            }
            catch (KeyNotFoundException ex)
            {
                return Results.NotFound(new { error = ex.Message });
            }
        })
        .WithSummary("Получить публичный профиль гида")
        .WithDescription("Возвращает публичный профиль гида (Bio, реквизиты, тариф) по username. 404, если пользователь не найден, заблокирован, профиль скрыт или он не является активным гидом.");

        return app;
    }
}
