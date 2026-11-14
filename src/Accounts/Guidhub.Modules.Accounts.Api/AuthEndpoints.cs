using Guidhub.Modules.Accounts.Application.Authentication;
using Guidhub.Modules.Accounts.Application.Authentication.Command.AuthenticateWithTelegram;
using Guidhub.Modules.Accounts.Application.Authentication.Command.DevLogin;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Hosting;

namespace Guidhub.Modules.Accounts.Api;

public static class AuthEndpoints
{
    public static IEndpointRouteBuilder MapAccountsAuthEndpoints(this IEndpointRouteBuilder app, IWebHostEnvironment env)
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
                Secure = true,
                SameSite = SameSiteMode.None,
                Expires = DateTimeOffset.UtcNow.AddDays(30),
                Path = "/"
            });

            return Results.Ok(new { result.UserId, result.Username, result.IsNewUser });
        });

        app.MapPost("/api/v1/auth/logout", (HttpContext http) =>
        {
            http.Response.Cookies.Delete("guidhub_auth", new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None,
                Path = "/"
            });
            return Results.Ok();
        });

        // Добавляем DevLogin ТОЛЬКО в Development
        if (env.IsDevelopment())
        {
            app.MapPost("/api/v1/auth/dev-login", async (
                DevLoginCommand command,
                IMediator mediator,
                HttpContext http,
                CancellationToken ct) =>
            {
                AuthenticateWithTelegramResult result = await mediator.Send(command, ct);

                http.Response.Cookies.Append("guidhub_auth", result.Token, new CookieOptions
                {
                    HttpOnly = true,
                    Secure = true,
                    SameSite = SameSiteMode.None,
                    Expires = DateTimeOffset.UtcNow.AddDays(30),
                    Path = "/"
                });

                return Results.Ok(new { result.UserId, result.Username, result.IsNewUser });
            });
        }


        return app;
    }
}
