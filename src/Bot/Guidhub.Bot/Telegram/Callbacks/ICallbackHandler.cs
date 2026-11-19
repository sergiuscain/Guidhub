using Telegram.Bot;
using Telegram.Bot.Types;

namespace Guidhub.Bot.Telegram.Callbacks;

public interface ICallbackHandler
{
    /// <summary>Префикс данных callback, например "privacy" для callback:privacy:public.</summary>
    string Prefix { get; }

    /// <summary>args — часть после префикса (data.Split(':').Skip(1)).</summary>
    Task HandleAsync(ITelegramBotClient bot, CallbackQuery cb, string[] args, CancellationToken ct);
}
