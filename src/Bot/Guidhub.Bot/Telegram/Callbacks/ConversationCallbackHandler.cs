using Guidhub.Bot.Telegram.Conversations;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace Guidhub.Bot.Telegram.Callbacks;

public sealed class ConversationCallbackHandler : ICallbackHandler
{
    public string Prefix => "conversation";

    private readonly IConversationStore _store;
    private readonly IReadOnlyList<IConversationHandler> _handlers;

    public ConversationCallbackHandler(IConversationStore store, IEnumerable<IConversationHandler> handlers)
    {
        _store = store;
        _handlers = handlers.ToList();
    }

    public async Task HandleAsync(ITelegramBotClient bot, CallbackQuery cb, string[] args, CancellationToken ct)
    {
        if (cb.From is null || cb.Message is null) return;
        long chatId = cb.Message.Chat.Id;
        long telegramId = cb.From.Id;

        if (args.Length == 0) { await bot.AnswerCallbackQuery(cb.Id, cancellationToken: ct); return; }

        if (!_store.TryGet(telegramId, out ConversationState? state))
        {
            await bot.AnswerCallbackQuery(cb.Id, "Нет активного диалога", cancellationToken: ct);
            return;
        }

        switch (args[0])
        {
            case "cancel":
                _store.Clear(telegramId);
                await bot.EditMessageReplyMarkup(chatId, cb.Message.MessageId, replyMarkup: null, cancellationToken: ct);
                await bot.SendMessage(chatId, "Отменено.", cancellationToken: ct);
                await bot.AnswerCallbackQuery(cb.Id, cancellationToken: ct);
                return;

            case "skip":
                IConversationHandler? handler = _handlers.FirstOrDefault(h => h.ConversationId == state.ConversationId);
                if (handler is null || !handler.CanSkip(state))
                {
                    await bot.AnswerCallbackQuery(cb.Id, "Пропустить нельзя", cancellationToken: ct);
                    return;
                }
                await bot.EditMessageReplyMarkup(chatId, cb.Message.MessageId, replyMarkup: null, cancellationToken: ct);
                await handler.HandleSkipAsync(bot, cb.Message, chatId, telegramId, state, ct);
                await bot.AnswerCallbackQuery(cb.Id, cancellationToken: ct);
                return;

            default:
                await bot.AnswerCallbackQuery(cb.Id, cancellationToken: ct);
                return;
        }
    }
}
