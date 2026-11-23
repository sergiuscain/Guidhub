using System.Collections.Concurrent;

namespace Guidhub.Bot.Telegram.Conversations;

public sealed class ConversationStore : IConversationStore
{
    private readonly ConcurrentDictionary<long, ConversationState> _states = new();

    public bool TryGet(long telegramId, out ConversationState state)
    {
        return _states.TryGetValue(telegramId, out state!);
    }

    public ConversationState Start(long telegramId, string conversationId, string firstStep)
    {
        ConversationState state = new ConversationState { ConversationId = conversationId, Step = firstStep };
        _states[telegramId] = state;
        return state;
    }

    public void Clear(long telegramId)
    {
        _states.TryRemove(telegramId, out _);
    }
}
