using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Guidhub.Bot.Api.Dtos;
using Guidhub.Bot.Configuration;
using Microsoft.Extensions.Options;

namespace Guidhub.Bot.Api;

public sealed class GuidhubApiClient : IGuidhubApiClient
{
    private static readonly JsonSerializerOptions JsonOpts = new(JsonSerializerDefaults.Web);

    private readonly HttpClient _http;
    private readonly ISessionStore _sessions;
    private readonly ILogger<GuidhubApiClient> _log;
    private readonly Uri _baseUri;

    public GuidhubApiClient(
        HttpClient http,
        ISessionStore sessions,
        IOptions<ApiOptions> apiOptions,
        ILogger<GuidhubApiClient> log)
    {
        _http = http;
        _sessions = sessions;
        _log = log;
        _baseUri = new Uri(apiOptions.Value.BaseUrl);
        _http.BaseAddress = _baseUri;
    }

    public async Task<ApiResult<DevLoginResponse>> DevLoginAsync(
        long telegramId, string? telegramUsername, CancellationToken ct)
    {
        var username = string.IsNullOrWhiteSpace(telegramUsername)
            ? $"tg_{telegramId}"
            : $"tg_{telegramUsername}";

        var req = new HttpRequestMessage(HttpMethod.Post, "/api/v1/auth/dev-login")
        {
            Content = JsonContent.Create(new DevLoginRequest(username), options: JsonOpts)
        };

        var resp = await _http.SendAsync(req, ct);
        if (!resp.IsSuccessStatusCode)
        {
            var body = await SafeRead(resp, ct);
            _log.LogWarning("DevLogin failed {Status}: {Body}", (int)resp.StatusCode, body);
            return ApiResult<DevLoginResponse>.Fail(body ?? resp.ReasonPhrase ?? "DevLogin failed", (int)resp.StatusCode);
        }

        StoreCookies(telegramId, resp);

        var dto = await resp.Content.ReadFromJsonAsync<DevLoginResponse>(JsonOpts, ct);
        return dto is null
            ? ApiResult<DevLoginResponse>.Fail("Empty DevLogin response", 200)
            : ApiResult<DevLoginResponse>.Ok(dto);
    }

    public async Task<ApiResult<MeDto>> GetMeAsync(long telegramId, CancellationToken ct)
    {
        var first = await SendWithCookies(HttpMethod.Get, "/api/v1/users/me", telegramId, ct);
        if (first.StatusCode == HttpStatusCode.Unauthorized)
        {
            _log.LogInformation("GetMe 401 for tg {TgId}, retrying after DevLogin", telegramId);
            var login = await DevLoginAsync(telegramId, telegramUsername: null, ct);
            if (!login.IsSuccess) return ApiResult<MeDto>.Fail(login.Error ?? "DevLogin failed", login.StatusCode);

            first = await SendWithCookies(HttpMethod.Get, "/api/v1/users/me", telegramId, ct);
        }

        if (!first.IsSuccessStatusCode)
        {
            var body = await SafeRead(first, ct);
            return ApiResult<MeDto>.Fail(body ?? first.ReasonPhrase ?? "GetMe failed", (int)first.StatusCode);
        }

        StoreCookies(telegramId, first);
        var dto = await first.Content.ReadFromJsonAsync<MeDto>(JsonOpts, ct);
        return dto is null
            ? ApiResult<MeDto>.Fail("Empty GetMe response", 200)
            : ApiResult<MeDto>.Ok(dto);
    }

    private async Task<HttpResponseMessage> SendWithCookies(
        HttpMethod method, string path, long telegramId, CancellationToken ct)
    {
        var req = new HttpRequestMessage(method, path);
        var container = _sessions.GetOrCreate(telegramId);
        var cookieHeader = container.GetCookieHeader(_baseUri);
        if (!string.IsNullOrEmpty(cookieHeader))
            req.Headers.Add("Cookie", cookieHeader);

        var resp = await _http.SendAsync(req, ct);
        StoreCookies(telegramId, resp);
        return resp;
    }

    private void StoreCookies(long telegramId, HttpResponseMessage resp)
    {
        if (!resp.Headers.TryGetValues("Set-Cookie", out var setCookies)) return;
        var container = _sessions.GetOrCreate(telegramId);
        foreach (var raw in setCookies)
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
}
