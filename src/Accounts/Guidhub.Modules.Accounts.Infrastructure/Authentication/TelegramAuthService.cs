using System.Globalization;
using System.Security.Cryptography;
using System.Text;
using Guidhub.Modules.Accounts.Application.Authentication;
using Microsoft.Extensions.Options;

namespace Guidhub.Modules.Accounts.Infrastructure.Authentication;

public sealed class TelegramAuthService : ITelegramAuthService
{
    private readonly TelegramAuthOptions _options;

    public TelegramAuthService(IOptions<TelegramAuthOptions> options)
    {
        _options = options.Value;
    }

    public bool Validate(TelegramAuthData data)
    {
        if (string.IsNullOrWhiteSpace(_options.BotToken))
            return false;

        var authDate = DateTimeOffset.FromUnixTimeSeconds(data.AuthDate).UtcDateTime;
        if ((DateTime.UtcNow - authDate).TotalSeconds > _options.AuthDataMaxAgeSeconds)
            return false;

        var fields = new SortedDictionary<string, string>(StringComparer.Ordinal)
        {
            // ОБЯЗАТЕЛЬНО InvariantCulture!
            ["auth_date"] = data.AuthDate.ToString(CultureInfo.InvariantCulture),
            ["id"] = data.Id.ToString(CultureInfo.InvariantCulture)
        };
        if (!string.IsNullOrEmpty(data.FirstName)) fields["first_name"] = data.FirstName;
        if (!string.IsNullOrEmpty(data.LastName)) fields["last_name"] = data.LastName;
        if (!string.IsNullOrEmpty(data.Username)) fields["username"] = data.Username;
        if (!string.IsNullOrEmpty(data.PhotoUrl)) fields["photo_url"] = data.PhotoUrl;

        var dataCheckString = string.Join("\n", fields.Select(kv => $"{kv.Key}={kv.Value}"));

        var secretKey = SHA256.HashData(Encoding.UTF8.GetBytes(_options.BotToken));

        using var hmac = new HMACSHA256(secretKey);
        var computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(dataCheckString));
        var computedHex = Convert.ToHexString(computedHash).ToLowerInvariant();

        var receivedHash = data.Hash.ToLowerInvariant();

        return CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(computedHex),
            Encoding.UTF8.GetBytes(receivedHash));
    }
}
