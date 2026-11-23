using Guidhub.Bot.Telegram.Conversations;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.ReplyMarkups;

namespace Guidhub.Bot.Telegram.Callbacks;

public sealed class ProfileCallbackHandler : ICallbackHandler
{
    public string Prefix => "profile";

    private readonly IConversationStore _conversations;

    public ProfileCallbackHandler(IConversationStore conversations)
    {
        _conversations = conversations;
    }

    public async Task HandleAsync(ITelegramBotClient bot, CallbackQuery cb, string[] args, CancellationToken ct)
    {
        if (cb.From is null || cb.Message is null) return;
        long chatId = cb.Message.Chat.Id;

        if (args.Length == 0)
        {
            await bot.AnswerCallbackQuery(cb.Id, cancellationToken: ct);
            return;
        }

        switch (args[0])
        {
            case "edit":
                if (args.Length < 2) { await bot.AnswerCallbackQuery(cb.Id, cancellationToken: ct); return; }
                string? field = args[1] switch
                {
                    "firstName" => EditProfileConversation.StepFirstName,
                    "lastName" => EditProfileConversation.StepLastName,
                    "phone" => EditProfileConversation.StepPhone,
                    _ => null
                };
                if (field is null) { await bot.AnswerCallbackQuery(cb.Id, cancellationToken: ct); return; }

                ConversationState state = _conversations.Start(cb.From.Id, EditProfileConversation.Id, field);

                List<InlineKeyboardButton[]> rows = new List<InlineKeyboardButton[]>();
                if (field != EditProfileConversation.StepFirstName)
                    rows.Add(new[] { InlineKeyboardButton.WithCallbackData("⏭ Пропустить", "conversation:skip") });
                rows.Add(new[] { InlineKeyboardButton.WithCallbackData("❌ Отмена", "conversation:cancel") });
                InlineKeyboardMarkup kb = new InlineKeyboardMarkup(rows);

                string prompt = field switch
                {
                    EditProfileConversation.StepFirstName => "Введите имя:",
                    EditProfileConversation.StepLastName => "Введите фамилию (⏭ — очистить):",
                    EditProfileConversation.StepPhone => "Введите телефон (⏭ — оставить как есть):",
                    _ => "Введите значение:"
                };

                Message sent = await bot.SendMessage(chatId, prompt, replyMarkup: kb, cancellationToken: ct);
                state.PromptMessageId = sent.MessageId;
                await bot.AnswerCallbackQuery(cb.Id, cancellationToken: ct);
                return;

            case "privacy":
                InlineKeyboardMarkup kbP = new InlineKeyboardMarkup(new[]
                {
                    new[]
                    {
                        InlineKeyboardButton.WithCallbackData("Сделать публичным", "privacy:public"),
                        InlineKeyboardButton.WithCallbackData("Сделать приватным", "privacy:private")
                    }
                });
                await bot.SendMessage(chatId, "Выберите приватность:", replyMarkup: kbP, cancellationToken: ct);
                await bot.AnswerCallbackQuery(cb.Id, cancellationToken: ct);
                return;

            case "delete":
                InlineKeyboardMarkup kbD = new InlineKeyboardMarkup(new[]
                {
                    new[]
                    {
                        InlineKeyboardButton.WithCallbackData("Да, удалить", "delete:confirm"),
                        InlineKeyboardButton.WithCallbackData("Отмена", "delete:cancel")
                    }
                });
                await bot.SendMessage(chatId, "Вы уверены? Аккаунт будет помечен на удаление.", replyMarkup: kbD, cancellationToken: ct);
                await bot.AnswerCallbackQuery(cb.Id, cancellationToken: ct);
                return;

            default:
                await bot.AnswerCallbackQuery(cb.Id, cancellationToken: ct);
                return;
        }
    }
}
