namespace Guidhub.Bot.Telegram.Conversations;

public interface IConversationStore
{
    bool TryGet(long telegramId, out ConversationState state);
    ConversationState Start(long telegramId, string conversationId, string firstStep);
    void Clear(long telegramId);
}
