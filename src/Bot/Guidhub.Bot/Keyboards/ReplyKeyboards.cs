using Telegram.Bot.Types.ReplyMarkups;

namespace Guidhub.Bot.Telegram.Keyboards;

public static class ReplyKeyboards
{
    public const string ProfileButton = "👤 Профиль";
    public const string SettingsButton = "⚙️ Настройки";
    public const string HelpButton = "📖 Помощь";

    public static ReplyKeyboardMarkup Main { get; } = new(new[]
    {
        new[] { new KeyboardButton(ProfileButton), new KeyboardButton(SettingsButton) },
        new[] { new KeyboardButton(HelpButton) }
    })
    {
        ResizeKeyboard = true,
        IsPersistent = false
    };
}
