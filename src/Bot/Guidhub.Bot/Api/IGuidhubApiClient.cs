using Guidhub.Bot.Api.Dtos;

namespace Guidhub.Bot.Api;

public interface IGuidhubApiClient
{
    /// <summary>Логин/создание пользователя через dev-login. Сохраняет cookie в сессию telegramId.</summary>
    Task<ApiResult<DevLoginResponse>> DevLoginAsync(
        long telegramId, string? telegramUsername, CancellationToken ct);

    /// <summary>GET /users/me. При 401 — авто-DevLogin и повтор.</summary>
    Task<ApiResult<MeDto>> GetMeAsync(long telegramId, CancellationToken ct);
}
