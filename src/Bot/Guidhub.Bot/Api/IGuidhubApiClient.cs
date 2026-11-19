using Guidhub.Bot.Api.Dtos;
using Guidhub.Bot.Dtos;
using Telegram.Bot.Types;

namespace Guidhub.Bot.Api;

public interface IGuidhubApiClient
{
    Task<ApiResult<AuthResponse>> DevLoginAsync(
        long telegramId, string? telegramUsername, CancellationToken ct);

    Task<ApiResult<AuthResponse>> TelegramBotLoginAsync(
        TelegramBotAuthRequest request, CancellationToken ct);

    Task<ApiResult<MeDto>> GetMeAsync(
        long telegramId, User? tgUser, CancellationToken ct);

    Task<ApiResult<MeDto>> UpdateMeAsync(
        long telegramId, User? tgUser, UpdateMyProfileRequest request, CancellationToken ct);

    Task<ApiResult<MeDto>> TogglePrivacyAsync(
        long telegramId, User? tgUser, bool isPublic, CancellationToken ct);

    Task<ApiResult> DeleteMeAsync(
        long telegramId, User? tgUser, CancellationToken ct);

    Task<ApiResult> BecomeGuideAsync(
    long telegramId, User? tgUser, BecomeGuideRequest request, CancellationToken ct);
}
