using Guidhub.Bot.Telegram.Conversations;
using Telegram.Bot;
using Telegram.Bot.Types;

public interface IConversationHandler
{
    string ConversationId { get; }

    Task HandleStepAsync(ITelegramBotClient bot, Message msg, ConversationState state, CancellationToken ct);

    /// <summary>Обработать callback, относящийся к этому FSM (префикс в Data). По умолчанию — ничего.</summary>
    Task HandleCallbackAsync(ITelegramBotClient bot, CallbackQuery cb, ConversationState state, CancellationToken ct)
    {
        return Task.CompletedTask;
    }

    /// <summary>Обработать «пропустить» для текущего шага (кнопка).</summary>
    Task HandleSkipAsync(ITelegramBotClient bot, Message? editFrom, long chatId, long telegramId, ConversationState state, CancellationToken ct);

    /// <summary>Можно ли пропустить текущий шаг (показывать ли кнопку ⏭).</summary>
    bool CanSkip(ConversationState state);
}
