using Guidhub.Bot.Api.Dtos;
using Guidhub.Bot.Configuration;
using Microsoft.Extensions.Options;
using System.Net;
using System.Text.Json;
using Telegram.Bot.Types;

namespace Guidhub.Bot.Api;

public sealed class GuidhubApiClient : IGuidhubApiClient
{
    private static readonly JsonSerializerOptions JsonOpts = new(JsonSerializerDefaults.Web);

    private readonly HttpClient _http;
    private readonly ISessionStore _sessions;
    private readonly ILogger<GuidhubApiClient> _log;
    private readonly Uri _baseUri;
    private readonly AuthOptions _authOptions;
    private readonly TelegramOptions _telegramOptions;

    public GuidhubApiClient(
        HttpClient http,
        ISessionStore sessions,
        IOptions<ApiOptions> apiOptions,
        IOptions<AuthOptions> authOptions,
        IOptions<TelegramOptions> telegramOptions,
        ILogger<GuidhubApiClient> log)
    {
        _http = http;
        _sessions = sessions;
        _log = log;
        _authOptions = authOptions.Value;
        _telegramOptions = telegramOptions.Value;
        _baseUri = new Uri(apiOptions.Value.BaseUrl);
        _http.BaseAddress = _baseUri;
    }

    // ---------- auth ----------

    public async Task<ApiResult<AuthResponse>> DevLoginAsync(
        long telegramId, string? telegramUsername, CancellationToken ct)
    {
        string username = string.IsNullOrWhiteSpace(telegramUsername)
            ? $"user_{telegramId}"
            : telegramUsername;

        HttpRequestMessage req = new HttpRequestMessage(HttpMethod.Post, "/api/v1/auth/dev-login")
        {
            Content = JsonContent.Create(new { username }, options: JsonOpts)
        };

        HttpResponseMessage resp = await _http.SendAsync(req, ct);
        if (!resp.IsSuccessStatusCode)
        {
            string? body = await SafeRead(resp, ct);
            _log.LogWarning("DevLogin failed {Status}: {Body}", resp.StatusCode, body);
            return ApiResult<AuthResponse>.Fail(body ?? resp.ReasonPhrase ?? "DevLogin failed", (int)resp.StatusCode);
        }

        StoreCookies(telegramId, resp);
        AuthResponse? dto = await resp.Content.ReadFromJsonAsync<AuthResponse>(JsonOpts, ct);
        return dto is null
            ? ApiResult<AuthResponse>.Fail("Empty DevLogin response", 200)
            : ApiResult<AuthResponse>.Ok(dto);
    }

    public async Task<ApiResult<AuthResponse>> TelegramBotLoginAsync(
        TelegramBotAuthRequest request, CancellationToken ct)
    {
        HttpRequestMessage req = new HttpRequestMessage(HttpMethod.Post, "/api/v1/auth/telegram-bot")
        {
            Content = JsonContent.Create(request, options: JsonOpts)
        };
        req.Headers.Add("X-Bot-Secret", _telegramOptions.BotSecret);

        HttpResponseMessage resp = await _http.SendAsync(req, ct);
        if (!resp.IsSuccessStatusCode)
        {
            string? body = await SafeRead(resp, ct);
            _log.LogWarning("TelegramBotLogin failed {Status}: {Body}", resp.StatusCode, body);
            return ApiResult<AuthResponse>.Fail(body ?? resp.ReasonPhrase ?? "Auth failed", (int)resp.StatusCode);
        }

        StoreCookies(request.TelegramId, resp);
        AuthResponse? dto = await resp.Content.ReadFromJsonAsync<AuthResponse>(JsonOpts, ct);
        return dto is null
            ? ApiResult<AuthResponse>.Fail("Empty auth response", 200)
            : ApiResult<AuthResponse>.Ok(dto);
    }

    private async Task<ApiResult<AuthResponse>> EnsureAuthAsync(
        long telegramId, User? tgUser, CancellationToken ct)
    {
        return _authOptions.Mode switch
        {
            "DevLogin" => await DevLoginAsync(telegramId, tgUser?.Username, ct),
            "TelegramBot" => await TelegramBotLoginAsync(new TelegramBotAuthRequest(
                telegramId,
                tgUser?.Username,
                tgUser?.FirstName,
                tgUser?.LastName), ct),
            _ => throw new InvalidOperationException($"Unknown Auth:Mode '{_authOptions.Mode}'")
        };
    }

    // ---------- profile ----------

    public async Task<ApiResult<MeDto>> GetMeAsync(
        long telegramId, User? tgUser, CancellationToken ct)
    {
        HttpResponseMessage resp = await SendWithCookies(HttpMethod.Get, "/api/v1/users/me", telegramId, ct);
        if (resp.StatusCode == HttpStatusCode.Unauthorized)
        {
            _log.LogInformation("GetMe 401 for tg {TgId}, retrying after EnsureAuth", telegramId);
            ApiResult<AuthResponse> login = await EnsureAuthAsync(telegramId, tgUser, ct);
            if (!login.IsSuccess)
                return ApiResult<MeDto>.Fail(login.Error ?? "Auth failed", login.StatusCode);

            resp = await SendWithCookies(HttpMethod.Get, "/api/v1/users/me", telegramId, ct);
        }

        if (!resp.IsSuccessStatusCode)
        {
            string? body = await SafeRead(resp, ct);
            return ApiResult<MeDto>.Fail(body ?? resp.ReasonPhrase ?? "GetMe failed", (int)resp.StatusCode);
        }

        MeDto? dto = await resp.Content.ReadFromJsonAsync<MeDto>(JsonOpts, ct);
        return dto is null
            ? ApiResult<MeDto>.Fail("Empty GetMe response", 200)
            : ApiResult<MeDto>.Ok(dto);
    }

    public async Task<ApiResult<MeDto>> UpdateMeAsync(
        long telegramId, User? tgUser, UpdateMyProfileRequest request, CancellationToken ct)
    {
        HttpResponseMessage resp = await SendWithCookies(HttpMethod.Put, "/api/v1/users/me", telegramId, ct,
            content: JsonContent.Create(request, options: JsonOpts));

        if (resp.StatusCode == HttpStatusCode.Unauthorized)
        {
            ApiResult<AuthResponse> login = await EnsureAuthAsync(telegramId, tgUser, ct);
            if (!login.IsSuccess)
                return ApiResult<MeDto>.Fail(login.Error ?? "Auth failed", login.StatusCode);

            resp = await SendWithCookies(HttpMethod.Put, "/api/v1/users/me", telegramId, ct,
                content: JsonContent.Create(request, options: JsonOpts));
        }

        if (!resp.IsSuccessStatusCode)
        {
            string? body = await SafeRead(resp, ct);
            return ApiResult<MeDto>.Fail(body ?? resp.ReasonPhrase ?? "UpdateMe failed", (int)resp.StatusCode);
        }

        // PUT /users/me может вернуть MeDto или пустое тело — обработаем оба случая
        string raw = await resp.Content.ReadAsStringAsync(ct);
        if (!string.IsNullOrWhiteSpace(raw))
        {
            try
            {
                MeDto? dto = JsonSerializer.Deserialize<MeDto>(raw, JsonOpts);
                if (dto is not null) return ApiResult<MeDto>.Ok(dto);
            }
            catch (JsonException) { /* fallthrough */ }
        }

        return await GetMeAsync(telegramId, tgUser, ct);
    }

    public async Task<ApiResult<MeDto>> TogglePrivacyAsync(
        long telegramId, User? tgUser, bool isPublic, CancellationToken ct)
    {
        HttpRequestMessage req = new HttpRequestMessage(HttpMethod.Patch, "/api/v1/users/me/privacy")
        {
            Content = JsonContent.Create(new TogglePrivacyRequest(isPublic), options: JsonOpts)
        };
        CookieContainer container = _sessions.GetOrCreate(telegramId);
        string cookie = container.GetCookieHeader(_baseUri);
        if (!string.IsNullOrEmpty(cookie)) req.Headers.Add("Cookie", cookie);

        HttpResponseMessage resp = await _http.SendAsync(req, ct);
        StoreCookies(telegramId, resp);

        if (resp.StatusCode == HttpStatusCode.Unauthorized)
        {
            ApiResult<AuthResponse> login = await EnsureAuthAsync(telegramId, tgUser, ct);
            if (!login.IsSuccess)
                return ApiResult<MeDto>.Fail(login.Error ?? "Auth failed", login.StatusCode);

            return await TogglePrivacyAsync(telegramId, tgUser, isPublic, ct);
        }

        if (!resp.IsSuccessStatusCode)
        {
            string? body = await SafeRead(resp, ct);
            return ApiResult<MeDto>.Fail(body ?? resp.ReasonPhrase ?? "TogglePrivacy failed", (int)resp.StatusCode);
        }

        // 204 или MeDto — в любом случае запрашиваем свежий профиль для консистентности
        return await GetMeAsync(telegramId, tgUser, ct);
    }

    public async Task<ApiResult> DeleteMeAsync(
        long telegramId, User? tgUser, CancellationToken ct)
    {
        HttpResponseMessage resp = await SendWithCookies(HttpMethod.Delete, "/api/v1/users/me", telegramId, ct);

        if (resp.StatusCode == HttpStatusCode.Unauthorized)
        {
            ApiResult<AuthResponse> login = await EnsureAuthAsync(telegramId, tgUser, ct);
            if (!login.IsSuccess)
                return ApiResult.Fail(login.Error ?? "Auth failed", login.StatusCode);

            resp = await SendWithCookies(HttpMethod.Delete, "/api/v1/users/me", telegramId, ct);
        }

        if (!resp.IsSuccessStatusCode)
        {
            string? body = await SafeRead(resp, ct);
            return ApiResult.Fail(body ?? resp.ReasonPhrase ?? "DeleteMe failed", (int)resp.StatusCode);
        }

        return ApiResult.Ok((int)resp.StatusCode);
    }

    // ---------- infra ----------

    private async Task<HttpResponseMessage> SendWithCookies(
        HttpMethod method, string path, long telegramId, CancellationToken ct,
        HttpContent? content = null)
    {
        HttpRequestMessage req = new HttpRequestMessage(method, path) { Content = content };
        CookieContainer container = _sessions.GetOrCreate(telegramId);
        string cookieHeader = container.GetCookieHeader(_baseUri);
        if (!string.IsNullOrEmpty(cookieHeader))
            req.Headers.Add("Cookie", cookieHeader);

        HttpResponseMessage resp = await _http.SendAsync(req, ct);
        StoreCookies(telegramId, resp);
        return resp;
    }

    private void StoreCookies(long telegramId, HttpResponseMessage resp)
    {
        if (!resp.Headers.TryGetValues("Set-Cookie", out IEnumerable<string>? setCookies)) return;
        CookieContainer container = _sessions.GetOrCreate(telegramId);
        foreach (string raw in setCookies)
        {
            try { container.SetCookies(_baseUri, raw); }
            catch (Exception ex) { _log.LogWarning(ex, "Bad Set-Cookie: {Raw}", raw); }
        }
    }

    private static async Task<string?> SafeRead(HttpResponseMessage resp, CancellationToken ct)
    {
        try { return await resp.Content.ReadAsStringAsync(ct); }
        catch { return null; }
    }

    public async Task<ApiResult> BecomeGuideAsync(
    long telegramId, User? tgUser, BecomeGuideRequest request, CancellationToken ct)
    {
        HttpResponseMessage resp = await SendWithCookies(HttpMethod.Post, "/api/v1/guides/become", telegramId, ct,
            content: JsonContent.Create(request, options: JsonOpts));

        if (resp.StatusCode == HttpStatusCode.Unauthorized)
        {
            ApiResult<AuthResponse> login = await EnsureAuthAsync(telegramId, tgUser, ct);
            if (!login.IsSuccess)
                return ApiResult.Fail(login.Error ?? "Auth failed", login.StatusCode);

            resp = await SendWithCookies(HttpMethod.Post, "/api/v1/guides/become", telegramId, ct,
                content: JsonContent.Create(request, options: JsonOpts));
        }

        if (!resp.IsSuccessStatusCode)
        {
            string? body = await SafeRead(resp, ct);
            return ApiResult.Fail(body ?? resp.ReasonPhrase ?? "BecomeGuide failed", (int)resp.StatusCode);
        }

        return ApiResult.Ok((int)resp.StatusCode);
    }

    // ---------- geography ----------

    public Task<ApiResult<List<CountryDto>>> GetCountriesAsync(
        long telegramId, User? tgUser, CancellationToken ct)
    {
        return GetListAsync<CountryDto>("/api/v1/geography/countries", telegramId, tgUser, ct);
    }

    public Task<ApiResult<List<RegionDto>>> GetRegionsAsync(
        long telegramId, User? tgUser, Guid countryId, CancellationToken ct)
    {
        return GetListAsync<RegionDto>($"/api/v1/geography/countries/{countryId}/regions", telegramId, tgUser, ct);
    }

    public Task<ApiResult<List<CityDto>>> GetCitiesAsync(
        long telegramId, User? tgUser, Guid regionId, CancellationToken ct)
    {
        return GetListAsync<CityDto>($"/api/v1/geography/regions/{regionId}/cities", telegramId, tgUser, ct);
    }

    public Task<ApiResult<List<LocationDto>>> GetLocationsAsync(
        long telegramId, User? tgUser, Guid cityId, CancellationToken ct)
    {
        return GetListAsync<LocationDto>($"/api/v1/geography/cities/{cityId}/locations", telegramId, tgUser, ct);
    }

    private async Task<ApiResult<List<T>>> GetListAsync<T>(
        string path, long telegramId, User? tgUser, CancellationToken ct)
    {
        HttpResponseMessage resp = await SendWithCookies(HttpMethod.Get, path, telegramId, ct);

        if (resp.StatusCode == HttpStatusCode.Unauthorized)
        {
            ApiResult<AuthResponse> login = await EnsureAuthAsync(telegramId, tgUser, ct);
            if (!login.IsSuccess)
                return ApiResult<List<T>>.Fail(login.Error ?? "Auth failed", login.StatusCode);

            resp = await SendWithCookies(HttpMethod.Get, path, telegramId, ct);
        }

        if (!resp.IsSuccessStatusCode)
        {
            string? body = await SafeRead(resp, ct);
            return ApiResult<List<T>>.Fail(body ?? resp.ReasonPhrase ?? $"GET {path} failed", (int)resp.StatusCode);
        }

        List<T>? list = await resp.Content.ReadFromJsonAsync<List<T>>(JsonOpts, ct);
        return list is null
            ? ApiResult<List<T>>.Fail("Empty response", 200)
            : ApiResult<List<T>>.Ok(list);
    }

    // ---------- tours ----------

    public Task<ApiResult<List<GuideEventListItemDto>>> GetMyEventsAsync(
        long telegramId, User? tgUser, Guid guideId, CancellationToken ct)
    {
        return GetListAsync<GuideEventListItemDto>($"/api/v1/tours/events/my", telegramId, tgUser, ct);
    }

    public async Task<ApiResult<EventDto>> GetEventAsync(
        long telegramId, User? tgUser, Guid eventId, CancellationToken ct)
    {
        HttpResponseMessage resp = await SendWithCookies(HttpMethod.Get, $"/api/v1/tours/events/my/{eventId}", telegramId, ct);

        if (resp.StatusCode == HttpStatusCode.Unauthorized)
        {
            ApiResult<AuthResponse> login = await EnsureAuthAsync(telegramId, tgUser, ct);
            if (!login.IsSuccess)
                return ApiResult<EventDto>.Fail(login.Error ?? "Auth failed", login.StatusCode);
            resp = await SendWithCookies(HttpMethod.Get, $"/api/v1/tours/events/{eventId}", telegramId, ct);
        }

        if (!resp.IsSuccessStatusCode)
        {
            string? body = await SafeRead(resp, ct);
            return ApiResult<EventDto>.Fail(body ?? resp.ReasonPhrase ?? "GetEvent failed", (int)resp.StatusCode);
        }

        EventDto? dto = await resp.Content.ReadFromJsonAsync<EventDto>(JsonOpts, ct);
        return dto is null
            ? ApiResult<EventDto>.Fail("Empty event response", 200)
            : ApiResult<EventDto>.Ok(dto);
    }

    public Task<ApiResult> PublishEventAsync(
        long telegramId, User? tgUser, Guid eventId, CancellationToken ct)
    {
        return PostEmptyAsync($"/api/v1/tours/events/{eventId}/publish", telegramId, tgUser, ct);
    }

    public Task<ApiResult> DeleteEventAsync(
        long telegramId, User? tgUser, Guid eventId, CancellationToken ct)
    {
        return DeleteEmptyAsync($"/api/v1/tours/events/{eventId}", telegramId, tgUser, ct);
    }

    // ---------- tours: create ----------

    public async Task<ApiResult<CreateEventResponse>> CreateEventAsync(
        long telegramId, User? tgUser, CreateEventRequest request, CancellationToken ct)
    {
        HttpResponseMessage resp = await SendWithCookies(HttpMethod.Post, "/api/v1/tours/events", telegramId, ct,
            content: JsonContent.Create(request, options: JsonOpts));

        if (resp.StatusCode == HttpStatusCode.Unauthorized)
        {
            ApiResult<AuthResponse> login = await EnsureAuthAsync(telegramId, tgUser, ct);
            if (!login.IsSuccess)
                return ApiResult<CreateEventResponse>.Fail(login.Error ?? "Auth failed", login.StatusCode);

            resp = await SendWithCookies(HttpMethod.Post, "/api/v1/tours/events", telegramId, ct,
                content: JsonContent.Create(request, options: JsonOpts));
        }

        if (!resp.IsSuccessStatusCode)
        {
            string? body = await SafeRead(resp, ct);
            return ApiResult<CreateEventResponse>.Fail(body ?? resp.ReasonPhrase ?? "CreateEvent failed", (int)resp.StatusCode);
        }

        CreateEventResponse? dto = await resp.Content.ReadFromJsonAsync<CreateEventResponse>(JsonOpts, ct);
        return dto is null
            ? ApiResult<CreateEventResponse>.Fail("Empty create response", 200)
            : ApiResult<CreateEventResponse>.Ok(dto);
    }

    // ---------- helpers ----------

    private async Task<ApiResult> PostEmptyAsync(
        string path, long telegramId, User? tgUser, CancellationToken ct)
    {
        HttpResponseMessage resp = await SendWithCookies(HttpMethod.Post, path, telegramId, ct);

        if (resp.StatusCode == HttpStatusCode.Unauthorized)
        {
            ApiResult<AuthResponse> login = await EnsureAuthAsync(telegramId, tgUser, ct);
            if (!login.IsSuccess)
                return ApiResult.Fail(login.Error ?? "Auth failed", login.StatusCode);
            resp = await SendWithCookies(HttpMethod.Post, path, telegramId, ct);
        }

        if (!resp.IsSuccessStatusCode)
        {
            string? body = await SafeRead(resp, ct);
            return ApiResult.Fail(body ?? resp.ReasonPhrase ?? $"POST {path} failed", (int)resp.StatusCode);
        }
        return ApiResult.Ok((int)resp.StatusCode);
    }

    private async Task<ApiResult> DeleteEmptyAsync(
        string path, long telegramId, User? tgUser, CancellationToken ct)
    {
        HttpResponseMessage resp = await SendWithCookies(HttpMethod.Delete, path, telegramId, ct);

        if (resp.StatusCode == HttpStatusCode.Unauthorized)
        {
            ApiResult<AuthResponse> login = await EnsureAuthAsync(telegramId, tgUser, ct);
            if (!login.IsSuccess)
                return ApiResult.Fail(login.Error ?? "Auth failed", login.StatusCode);
            resp = await SendWithCookies(HttpMethod.Delete, path, telegramId, ct);
        }

        if (!resp.IsSuccessStatusCode)
        {
            string? body = await SafeRead(resp, ct);
            return ApiResult.Fail(body ?? resp.ReasonPhrase ?? $"DELETE {path} failed", (int)resp.StatusCode);
        }
        return ApiResult.Ok((int)resp.StatusCode);
    }

    // ---------- slots ----------

    public Task<ApiResult<List<SlotDto>>> GetMyEventSlotsAsync(
        long telegramId, User? tgUser, Guid eventId, CancellationToken ct)
    {
        return GetListAsync<SlotDto>($"/api/v1/slots/events/my/{eventId}", telegramId, tgUser, ct);
    }

    public async Task<ApiResult<CreateSlotResponse>> CreateSlotAsync(
        long telegramId, User? tgUser, Guid eventId, CreateSlotRequest request, CancellationToken ct)
    {
        string path = $"/api/v1/slots/events/{eventId}";
        HttpResponseMessage resp = await SendWithCookies(HttpMethod.Post, path, telegramId, ct,
            content: JsonContent.Create(request, options: JsonOpts));

        if (resp.StatusCode == HttpStatusCode.Unauthorized)
        {
            ApiResult<AuthResponse> login = await EnsureAuthAsync(telegramId, tgUser, ct);
            if (!login.IsSuccess)
                return ApiResult<CreateSlotResponse>.Fail(login.Error ?? "Auth failed", login.StatusCode);

            resp = await SendWithCookies(HttpMethod.Post, path, telegramId, ct,
                content: JsonContent.Create(request, options: JsonOpts));
        }

        if (!resp.IsSuccessStatusCode)
        {
            string? body = await SafeRead(resp, ct);
            return ApiResult<CreateSlotResponse>.Fail(body ?? resp.ReasonPhrase ?? "CreateSlot failed", (int)resp.StatusCode);
        }

        CreateSlotResponse? dto = await resp.Content.ReadFromJsonAsync<CreateSlotResponse>(JsonOpts, ct);
        return dto is null
            ? ApiResult<CreateSlotResponse>.Fail("Empty create-slot response", 200)
            : ApiResult<CreateSlotResponse>.Ok(dto);
    }

    public Task<ApiResult> CancelSlotAsync(
        long telegramId, User? tgUser, Guid slotId, CancellationToken ct)
    {
        return PostEmptyAsync($"/api/v1/slots/{slotId}/cancel", telegramId, tgUser, ct);
    }
}
