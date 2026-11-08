namespace Guidhub.Modules.Accounts.Application.Authentication;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Secret { get; set; } = default!;
    public string Issuer { get; set; } = "Guidhub";
    public string Audience { get; set; } = "Guidhub";
    public int ExpirationDays { get; set; } = 30;
}
