using Guidhub.Bot.Telegram.Conversations;
using Telegram.Bot;
using Telegram.Bot.Types;

public interface IConversationHandler
{
    string ConversationId { get; }
    Task HandleStepAsync(ITelegramBotClient bot, Message msg, ConversationState state, CancellationToken ct);

    /// <summary>Обработать «пропустить» для текущего шага (кнопка).</summary>
    Task HandleSkipAsync(ITelegramBotClient bot, Message? editFrom, long chatId, long telegramId, ConversationState state, CancellationToken ct);

    /// <summary>Можно ли пропустить текущий шаг (показывать ли кнопку ⏭).</summary>
    bool CanSkip(ConversationState state);
}
