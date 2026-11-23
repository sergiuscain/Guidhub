using Telegram.Bot;
using Telegram.Bot.Types;

namespace Guidhub.Bot.Telegram.Callbacks;

public sealed class CallbackRouter
{
    private readonly IReadOnlyDictionary<string, ICallbackHandler> _handlers;
    private readonly ILogger<CallbackRouter> _log;

    public CallbackRouter(IEnumerable<ICallbackHandler> handlers, ILogger<CallbackRouter> log)
    {
        _handlers = handlers.ToDictionary(h => h.Prefix, StringComparer.OrdinalIgnoreCase);
        _log = log;
    }

    public async Task HandleAsync(ITelegramBotClient bot, CallbackQuery cb, CancellationToken ct)
    {
        try
        {
            if (string.IsNullOrEmpty(cb.Data))
            {
                await bot.AnswerCallbackQuery(cb.Id, cancellationToken: ct);
                return;
            }

            string[] parts = cb.Data.Split(':');
            string prefix = parts[0];
            string[] args = parts.Length > 1 ? parts[1..] : Array.Empty<string>();

            if (_handlers.TryGetValue(prefix, out ICallbackHandler? handler))
                await handler.HandleAsync(bot, cb, args, ct);
            else
                await bot.AnswerCallbackQuery(cb.Id, "Действие недоступно", cancellationToken: ct);
        }
        catch (Exception ex)
        {
            _log.LogError(ex, "CallbackRouter error for data {Data}", cb.Data);
            try { await bot.AnswerCallbackQuery(cb.Id, "Ошибка", cancellationToken: ct); } catch { /* ignore */ }
        }
    }
}
