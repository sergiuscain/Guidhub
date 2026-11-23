using Guidhub.Bot.Telegram.Conversations;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.ReplyMarkups;

namespace Guidhub.Bot.Telegram.Callbacks;

public sealed class GuideCallbackHandler : ICallbackHandler
{
    public string Prefix => "guide";

    private readonly IConversationStore _conversations;

    public GuideCallbackHandler(IConversationStore conversations)
    {
        _conversations = conversations;
    }

    public async Task HandleAsync(ITelegramBotClient bot, CallbackQuery cb, string[] args, CancellationToken ct)
    {
        if (cb.From is null || cb.Message is null) return;
        long chatId = cb.Message.Chat.Id;

        if (args.Length == 0 || args[0] != "become")
        {
            await bot.AnswerCallbackQuery(cb.Id, cancellationToken: ct);
            return;
        }

        ConversationState state = _conversations.Start(cb.From.Id, BecomeGuideConversation.Id, BecomeGuideConversation.StepBio);

        InlineKeyboardMarkup kb = new InlineKeyboardMarkup(new[]
        {
            new[] { InlineKeyboardButton.WithCallbackData("⏭ Пропустить", "conversation:skip") },
            new[] { InlineKeyboardButton.WithCallbackData("❌ Отмена", "conversation:cancel") }
        });
        Message sent = await bot.SendMessage(chatId, "Введите био (или ⏭ Пропустить):", replyMarkup: kb, cancellationToken: ct);
        state.PromptMessageId = sent.MessageId;

        await bot.AnswerCallbackQuery(cb.Id, cancellationToken: ct);
    }
}
