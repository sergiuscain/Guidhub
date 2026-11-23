using Guidhub.Modules.Accounts.Api.Dto;
using Guidhub.Modules.Accounts.Application.Authentication;
using Guidhub.Modules.Accounts.Application.Authentication.Command.AuthenticateWithTelegram;
using Guidhub.Modules.Accounts.Application.Authentication.Command.DevLogin;
using Guidhub.Modules.Accounts.Application.Authentication.Command.TelegramBotLogin;
using MediatR;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;

namespace Guidhub.Modules.Accounts.Api;

public static class AuthEndpoints
{
    public static IEndpointRouteBuilder MapAccountsAuthEndpoints(this IEndpointRouteBuilder app, IWebHostEnvironment env)
    {
        RouteGroupBuilder group = app.MapGroup("/api/v1/auth")
            .WithTags("Auth");

        group.MapPost("/telegram", async (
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
        })
        .WithSummary("Вход через Telegram")
        .WithDescription("Принимает данные от Telegram Login Widget, проверяет хеш и выдает JWT куку.");

        group.MapPost("/logout", (HttpContext http) =>
        {
            http.Response.Cookies.Delete("guidhub_auth", new CookieOptions
            {
                HttpOnly = true,
                Secure = true,
                SameSite = SameSiteMode.None,
                Path = "/"
            });
            return Results.Ok();
        })
        .WithSummary("Выход")
        .WithDescription("Удаляет JWT куку.");

        group.MapPost("/telegram-bot", async (
            TelegramBotAuthRequest request,
            IMediator mediator,
            HttpContext http,
            IConfiguration config,
            CancellationToken ct) =>
        {
            string? expected = config["Bot:Secret"];
            string provided = http.Request.Headers["X-Bot-Secret"].ToString();

            if (string.IsNullOrEmpty(expected) || string.IsNullOrEmpty(provided) ||
                !System.Security.Cryptography.CryptographicOperations.FixedTimeEquals(
                    System.Text.Encoding.UTF8.GetBytes(provided),
                    System.Text.Encoding.UTF8.GetBytes(expected)))
            {
                return Results.Unauthorized();
            }

            if (request.TelegramId <= 0)
                return Results.BadRequest(new { error = "telegramId required" });

            TelegramBotLoginCommand command = new TelegramBotLoginCommand(
                request.TelegramId,
                request.TelegramUsername,
                request.Username,
                request.FirstName,
                request.LastName,
                request.PhotoUrl);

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
        })
        .WithSummary("Вход через Telegram-бота (внутренний)")
        .WithDescription("Для авторизации изнутри Telegram Mini App или бота. Требует X-Bot-Secret.");

        if (env.IsDevelopment())
        {
            group.MapPost("/dev-login", async (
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
            })
            .WithSummary("Dev-Login (Только для разработки)")
            .WithDescription("Быстрый вход по username без пароля. Доступен только в Development.");
        }

        return app;
    }
}
