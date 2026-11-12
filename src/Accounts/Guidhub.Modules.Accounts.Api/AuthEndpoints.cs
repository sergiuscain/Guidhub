using Guidhub.Modules.Accounts.Application.Authentication;
using Guidhub.Modules.Accounts.Application.Authentication.Command.AuthenticateWithTelegram;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Guidhub.Modules.Accounts.Api;

public static class AuthEndpoints
{
    public static IEndpointRouteBuilder MapAccountsAuthEndpoints(this IEndpointRouteBuilder app)
    {
        app.MapPost("/api/v1/auth/telegram", async (
            TelegramAuthData data,
            IMediator mediator,
            HttpContext http,
            CancellationToken ct) =>
        {
            AuthenticateWithTelegramResult result = await mediator.Send(new AuthenticateWithTelegramCommand(data), ct);

            http.Response.Cookies.Append("guidhub_auth", result.Token, new CookieOptions
            {
                HttpOnly = true,
                Secure = http.Request.IsHttps,
                SameSite = SameSiteMode.Lax,
                Expires = DateTimeOffset.UtcNow.AddDays(30)
            });

            return Results.Ok(new { result.UserId, result.Username, result.IsNewUser });
        });

        app.MapPost("/api/v1/auth/logout", (HttpContext http) =>
        {
            http.Response.Cookies.Delete("guidhub_auth");
            return Results.Ok();
        });

        return app;
    }
}
