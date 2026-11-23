using Guidhub.Bot.Api;
using Guidhub.Bot.Telegram.Conversations;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace Guidhub.Bot.Telegram.Callbacks;

public sealed class DeleteAccountCallbackHandler : ICallbackHandler
{
    public string Prefix => "delete";

    private readonly IGuidhubApiClient _api;
    private readonly ISessionStore _sessions;
    private readonly IConversationStore _conversations;

    public DeleteAccountCallbackHandler(
        IGuidhubApiClient api, ISessionStore sessions, IConversationStore conversations)
    {
        _api = api;
        _sessions = sessions;
        _conversations = conversations;
    }

    public async Task HandleAsync(ITelegramBotClient bot, CallbackQuery cb, string[] args, CancellationToken ct)
    {
        if (cb.From is null || cb.Message is null) return;
        if (args.Length == 0) { await bot.AnswerCallbackQuery(cb.Id, cancellationToken: ct); return; }

        long chatId = cb.Message.Chat.Id;

        if (args[0].Equals("cancel", StringComparison.OrdinalIgnoreCase))
        {
            await bot.EditMessageText(chatId, cb.Message.MessageId, "Удаление отменено.", cancellationToken: ct);
            await bot.AnswerCallbackQuery(cb.Id, cancellationToken: ct);
            return;
        }

        if (!args[0].Equals("confirm", StringComparison.OrdinalIgnoreCase))
        {
            await bot.AnswerCallbackQuery(cb.Id, cancellationToken: ct);
            return;
        }

        ApiResult r = await _api.DeleteMeAsync(cb.From.Id, cb.From, ct);
        if (!r.IsSuccess)
        {
            await bot.AnswerCallbackQuery(cb.Id, $"Ошибка: {r.Error}", showAlert: true, cancellationToken: ct);
            return;
        }

        _sessions.Clear(cb.From.Id);
        _conversations.Clear(cb.From.Id);

        await bot.EditMessageText(
            chatId, cb.Message.MessageId,
            "Аккаунт помечен на удаление. В течение 30 дней можно восстановить, написав /start.",
            cancellationToken: ct);
        await bot.AnswerCallbackQuery(cb.Id, cancellationToken: ct);
    }
}
