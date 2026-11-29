using Guidhub.Bot.Api.Dtos;
using Telegram.Bot.Types;

namespace Guidhub.Bot.Api;

public interface IGuidhubApiClient
{
    Task<ApiResult<AuthResponse>> DevLoginAsync(long telegramId, string? telegramUsername, CancellationToken ct);

    Task<ApiResult<AuthResponse>> TelegramBotLoginAsync(TelegramBotAuthRequest request, CancellationToken ct);

    Task<ApiResult<MeDto>> GetMeAsync(long telegramId, User? tgUser, CancellationToken ct);

    Task<ApiResult<MeDto>> UpdateMeAsync(long telegramId, User? tgUser, UpdateMyProfileRequest request, CancellationToken ct);

    Task<ApiResult<MeDto>> TogglePrivacyAsync(long telegramId, User? tgUser, bool isPublic, CancellationToken ct);

    Task<ApiResult> DeleteMeAsync(long telegramId, User? tgUser, CancellationToken ct);

    Task<ApiResult> BecomeGuideAsync(long telegramId, User? tgUser, BecomeGuideRequest request, CancellationToken ct);

    Task<ApiResult<List<CountryDto>>> GetCountriesAsync(long telegramId, User? tgUser, CancellationToken ct);
    Task<ApiResult<List<RegionDto>>> GetRegionsAsync(long telegramId, User? tgUser, Guid countryId, CancellationToken ct);
    Task<ApiResult<List<CityDto>>> GetCitiesAsync(long telegramId, User? tgUser, Guid regionId, CancellationToken ct);
    Task<ApiResult<List<LocationDto>>> GetLocationsAsync(long telegramId, User? tgUser, Guid cityId, CancellationToken ct);
    Task<ApiResult<List<GuideEventListItemDto>>> GetMyEventsAsync(long telegramId, User? tgUser, Guid guideId, CancellationToken ct);
    Task<ApiResult<EventDto>> GetEventAsync(long telegramId, User? tgUser, Guid eventId, CancellationToken ct);
    Task<ApiResult> PublishEventAsync(long telegramId, User? tgUser, Guid eventId, CancellationToken ct);
    Task<ApiResult> DeleteEventAsync(long telegramId, User? tgUser, Guid eventId, CancellationToken ct);
    Task<ApiResult<CreateEventResponse>> CreateEventAsync(long telegramId, User? tgUser, CreateEventRequest request, CancellationToken ct);
    Task<ApiResult<List<SlotDto>>> GetMyEventSlotsAsync(long telegramId, User? tgUser, Guid eventId, CancellationToken ct);
    Task<ApiResult<CreateSlotResponse>> CreateSlotAsync(long telegramId, User? tgUser, Guid eventId, CreateSlotRequest request, CancellationToken ct);
    Task<ApiResult> CancelSlotAsync(long telegramId, User? tgUser, Guid slotId, CancellationToken ct);
}
