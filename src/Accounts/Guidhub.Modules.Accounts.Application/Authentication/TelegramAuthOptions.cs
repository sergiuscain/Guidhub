namespace Guidhub.Modules.Accounts.Application.Authentication;

public sealed class TelegramAuthOptions
{
    public const string SectionName = "Telegram";

    public string BotToken { get; set; } = default!;
    public string BotUsername { get; set; } = default!;
    public int AuthDataMaxAgeSeconds { get; set; } = 86400; // 24 часа
}
