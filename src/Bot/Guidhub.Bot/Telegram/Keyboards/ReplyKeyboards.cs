using Guidhub.Bot.Api.Dtos;
using Telegram.Bot.Types.ReplyMarkups;

namespace Guidhub.Bot.Telegram.Keyboards;

public static class ReplyKeyboards
{
    public const string ProfileButton = "👤 Профиль";
    public const string BecomeGuideButton = "⭐ Стать гидом";
    public const string GeographyButton = "🧭 География";
    public const string MyEventsButton = "🎫 Мои мероприятия";
    public const string BookingsButton = "📅 Заявки";
    public const string HelpButton = "📖 Помощь";

    public static ReplyKeyboardMarkup Build(MeDto? me)
    {
        bool isGuide = me?.IsGuide() == true;
        List<KeyboardButton[]> rows = new List<KeyboardButton[]>();

        if (isGuide)
        {
            rows.Add(new[] { new KeyboardButton(ProfileButton), new KeyboardButton(MyEventsButton) });
            rows.Add(new[] { new KeyboardButton(GeographyButton), new KeyboardButton(BookingsButton) });
        }
        else
        {
            rows.Add(new[] { new KeyboardButton(ProfileButton), new KeyboardButton(BecomeGuideButton) });
            rows.Add(new[] { new KeyboardButton(GeographyButton) });
        }

        rows.Add(new[] { new KeyboardButton(HelpButton) });

        return new ReplyKeyboardMarkup(rows) { ResizeKeyboard = true, IsPersistent = false };
    }

    public static ReplyKeyboardMarkup Fallback()
    {
        return new(new[]
    {
        new[] { new KeyboardButton(ProfileButton), new KeyboardButton(BecomeGuideButton) },
        new[] { new KeyboardButton(GeographyButton) },
        new[] { new KeyboardButton(HelpButton) }
    })
        {
            ResizeKeyboard = true,
            IsPersistent = false
        };
    }
}
