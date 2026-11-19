namespace Guidhub.Bot.Telegram.Conversations;

public sealed class ConversationState
{
    public required string ConversationId { get; init; }
    public required string Step { get; set; }
    public long? PromptMessageId { get; set; }
    public Dictionary<string, object?> Data { get; } = new();
}
