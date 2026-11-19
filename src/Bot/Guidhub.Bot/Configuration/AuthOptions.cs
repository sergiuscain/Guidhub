namespace Guidhub.Bot.Configuration;

public sealed class AuthOptions
{
    public const string SectionName = "Auth";

    /// <summary>DevLogin | TelegramBot. Пока реализован только DevLogin.</summary>
    public string Mode { get; init; } = "DevLogin";
}
