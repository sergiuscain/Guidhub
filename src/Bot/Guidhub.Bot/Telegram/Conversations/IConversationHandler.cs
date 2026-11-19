using Telegram.Bot;
using Telegram.Bot.Types;

namespace Guidhub.Bot.Telegram.Conversations;

public interface IConversationHandler
{
    string ConversationId { get; }
    Task HandleStepAsync(ITelegramBotClient bot, Message msg, ConversationState state, CancellationToken ct);
}
