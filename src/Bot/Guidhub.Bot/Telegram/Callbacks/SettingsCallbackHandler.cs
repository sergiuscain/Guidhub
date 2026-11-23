using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.ReplyMarkups;

namespace Guidhub.Bot.Telegram.Callbacks;

public sealed class SettingsCallbackHandler : ICallbackHandler
{
    public string Prefix => "settings";

    public async Task HandleAsync(ITelegramBotClient bot, CallbackQuery cb, string[] args, CancellationToken ct)
    {
        if (cb.From is null || cb.Message is null) return;
        long chatId = cb.Message.Chat.Id;

        if (args.Length == 0) { await bot.AnswerCallbackQuery(cb.Id, cancellationToken: ct); return; }

        switch (args[0])
        {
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
                break;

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
                break;
        }

        await bot.AnswerCallbackQuery(cb.Id, cancellationToken: ct);
    }
}
