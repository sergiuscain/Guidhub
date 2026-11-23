using Guidhub.Bot.Api;
using Guidhub.Bot.Api.Dtos;
using Guidhub.Bot.Configuration;
using Guidhub.Bot.Telegram.Conversations;
using Microsoft.Extensions.Options;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;

namespace Guidhub.Bot.Telegram.Callbacks;

public sealed class EventsCallbackHandler : ICallbackHandler
{
    public string Prefix => "event";

    private readonly IGuidhubApiClient _api;
    private readonly TelegramOptions _tg;
    private readonly IConversationStore _conversations;

    public EventsCallbackHandler(
        IGuidhubApiClient api,
        IOptions<TelegramOptions> tg,
        IConversationStore conversations)
    {
        _api = api;
        _tg = tg.Value;
        _conversations = conversations;
    }

    // ---------- entry point из reply-меню ----------

    public async Task SendListAsync(ITelegramBotClient bot, long chatId, User from, CancellationToken ct)
    {
        ApiResult<MeDto> me = await _api.GetMeAsync(from.Id, from, ct);
        if (!me.IsSuccess || me.Value is null)
        {
            await bot.SendMessage(chatId, $"Не удалось получить профиль: {me.Error}", cancellationToken: ct);
            return;
        }
        if (!me.Value.IsGuide())
        {
            await bot.SendMessage(chatId, "Раздел только для гидов. Нажмите ⭐ Стать гидом.", cancellationToken: ct);
            return;
        }

        ApiResult<List<GuideEventListItemDto>> r = await _api.GetMyEventsAsync(from.Id, from, me.Value.Id, ct);
        if (!r.IsSuccess || r.Value is null)
        {
            await bot.SendMessage(chatId, $"Не удалось загрузить мероприятия: {r.Error}", cancellationToken: ct);
            return;
        }

        if (r.Value.Count == 0)
        {
            InlineKeyboardMarkup emptyKb = new InlineKeyboardMarkup(new[]
            {
        new[] { InlineKeyboardButton.WithCallbackData("➕ Создать мероприятие", "event:create") }
    });
            await bot.SendMessage(chatId,
                "🎫 У вас пока нет мероприятий.",
                replyMarkup: emptyKb, cancellationToken: ct);
            return;
        }

        List<InlineKeyboardButton[]> rows = r.Value
            .Select(e => new[] { InlineKeyboardButton.WithCallbackData(
                $"{StatusLable(e.Status)} {Truncate(e.Title, 40)} — {e.Price:0} ₽",
                $"event:view:{e.Id}") })
            .ToList();
        rows.Add(new[] { InlineKeyboardButton.WithCallbackData("➕ Создать мероприятие", "event:create") });

        await bot.SendMessage(chatId, "🎫 Ваши мероприятия:",
            replyMarkup: new InlineKeyboardMarkup(rows), cancellationToken: ct);
    }

    // ---------- callback dispatch ----------

    public async Task HandleAsync(ITelegramBotClient bot, CallbackQuery cb, string[] args, CancellationToken ct)
    {
        if (cb.From is null || cb.Message is null) return;
        long chatId = cb.Message.Chat.Id;
        int msgId = cb.Message.MessageId;
        User from = cb.From;

        if (args.Length == 0) { await bot.AnswerCallbackQuery(cb.Id, cancellationToken: ct); return; }

        switch (args[0])
        {
            case "list":
                await EditListAsync(bot, chatId, msgId, from, ct);
                break;

            case "view" when args.Length >= 2 && Guid.TryParse(args[1], out Guid viewId):
                await EditCardAsync(bot, chatId, msgId, from, viewId, ct);
                break;

            case "publish" when args.Length >= 2 && Guid.TryParse(args[1], out Guid pubId):
                await HandlePublishAsync(bot, chatId, msgId, from, pubId, ct);
                break;

            case "delete" when args.Length >= 2 && Guid.TryParse(args[1], out Guid delId):
                await ShowDeleteConfirmAsync(bot, chatId, msgId, delId, ct);
                break;

            case "delete_confirm" when args.Length >= 2 && Guid.TryParse(args[1], out Guid confId):
                await HandleDeleteConfirmAsync(bot, chatId, msgId, from, confId, ct);
                break;

            case "create":
                // Стартуем FSM создания мероприятия.
                // Шаг "title" — первое текстовое поле. Prompt с кнопкой отмены (cev:cancel).
                ConversationState st = _conversations.Start(from.Id, CreateEventConversation.Id, "title");
                InlineKeyboardMarkup startKb = new InlineKeyboardMarkup(new[]
                {
        new[] { InlineKeyboardButton.WithCallbackData("❌ Отмена", "cev:cancel") }
    });
                Message sent = await bot.SendMessage(chatId, "Введите название мероприятия:",
                    replyMarkup: startKb, cancellationToken: ct);
                st.PromptMessageId = sent.MessageId;
                break;

            default:
                await bot.AnswerCallbackQuery(cb.Id, cancellationToken: ct);
                return;
        }

        await bot.AnswerCallbackQuery(cb.Id, cancellationToken: ct);
    }

    // ---------- screens ----------

    private async Task EditListAsync(ITelegramBotClient bot, long chatId, int msgId, User from, CancellationToken ct)
    {
        ApiResult<MeDto> me = await _api.GetMeAsync(from.Id, from, ct);
        if (!me.IsSuccess || me.Value is null)
        {
            await EditAsync(bot, chatId, msgId, $"Не удалось получить профиль: {me.Error}", null, ct);
            return;
        }

        ApiResult<List<GuideEventListItemDto>> r = await _api.GetMyEventsAsync(from.Id, from, me.Value.Id, ct);
        if (!r.IsSuccess || r.Value is null)
        {
            await EditAsync(bot, chatId, msgId, $"Не удалось загрузить мероприятия: {r.Error}", null, ct);
            return;
        }

        if (r.Value.Count == 0)
        {
            InlineKeyboardMarkup emptyKb = new InlineKeyboardMarkup(new[]
            {
        new[] { InlineKeyboardButton.WithCallbackData("➕ Создать мероприятие", "event:create") }
    });
            await EditAsync(bot, chatId, msgId, "🎫 У вас пока нет мероприятий.", emptyKb, ct);
            return;
        }

        List<InlineKeyboardButton[]> rows = r.Value
            .Select(e => new[] { InlineKeyboardButton.WithCallbackData(
                $"{StatusLable(e.Status)} {Truncate(e.Title, 40)} — {e.Price:0} ₽",
                $"event:view:{e.Id}") })
            .ToList();
        rows.Add(new[] { InlineKeyboardButton.WithCallbackData("➕ Создать мероприятие", "event:create") });

        await EditAsync(bot, chatId, msgId, "🎫 Ваши мероприятия:",
            new InlineKeyboardMarkup(rows), ct);
    }

    private async Task EditCardAsync(
        ITelegramBotClient bot, long chatId, int msgId, User from, Guid eventId, CancellationToken ct)
    {
        ApiResult<EventDto> r = await _api.GetEventAsync(from.Id, from, eventId, ct);
        if (!r.IsSuccess || r.Value is null)
        {
            await EditAsync(bot, chatId, msgId, $"Не удалось загрузить мероприятие: {r.Error}", null, ct);
            return;
        }

        EventDto e = r.Value;
        string payment = e.PaymentType switch
        {
            "Full" => "полная оплата",
            "Prepayment" => "предоплата",
            "PaidLocally" => "оплата на месте",
            _ => e.PaymentType
        };
        string? duration = e.DurationExcursion;

        string text =
            $"<b>{Escape(e.Title)}</b>\n" +
            $"Статус: {StatusLable(e.Status)} {Escape(e.Status)}\n" +
            $"Цена: {e.Price:0} {Escape(e.Currency)} ({Escape(payment)})\n" +
            $"Место сбора: {Escape(e.DeparturePoint)}\n" +
            $"Длительность: {Escape(duration)}\n\n" +
            $"{Escape(e.Description)}";

        List<InlineKeyboardButton[]> buttons = new List<InlineKeyboardButton[]>();
        if (e.Status == "Draft")
            buttons.Add(new[] { InlineKeyboardButton.WithCallbackData("📢 Опубликовать", $"event:publish:{e.Id}") });
        buttons.Add(new[] { InlineKeyboardButton.WithCallbackData("📅 Слоты", $"slot:list:{e.Id}") });
        buttons.Add(new[] { InlineKeyboardButton.WithCallbackData("🗑 Удалить", $"event:delete:{e.Id}") });
        buttons.Add(new[] { InlineKeyboardButton.WithCallbackData("⬅️ К списку", "event:list") });

        await EditAsync(bot, chatId, msgId, text, new InlineKeyboardMarkup(buttons), ct);
    }

    private async Task HandlePublishAsync(
        ITelegramBotClient bot, long chatId, int msgId, User from, Guid eventId, CancellationToken ct)
    {
        ApiResult r = await _api.PublishEventAsync(from.Id, from, eventId, ct);
        if (!r.IsSuccess)
        {
            await EditAsync(bot, chatId, msgId, $"Не удалось опубликовать: {r.Error}", null, ct);
            return;
        }

        string link = $"https://t.me/{_tg.BotUsername}?start=event_{eventId}";
        string text =
            "✅ Мероприятие опубликовано.\n\n" +
            $"Ссылка для клиентов:\n<code>{Escape(link)}</code>";

        await bot.SendMessage(chatId, text, parseMode: ParseMode.Html, cancellationToken: ct);
        // перерисуем карточку
        await EditCardAsync(bot, chatId, msgId, from, eventId, ct);
    }

    private async Task ShowDeleteConfirmAsync(
        ITelegramBotClient bot, long chatId, int msgId, Guid eventId, CancellationToken ct)
    {
        InlineKeyboardMarkup kb = new InlineKeyboardMarkup(new[]
        {
            new[]
            {
                InlineKeyboardButton.WithCallbackData("Да, удалить", $"event:delete_confirm:{eventId}"),
                InlineKeyboardButton.WithCallbackData("Отмена", $"event:view:{eventId}")
            }
        });
        await EditAsync(bot, chatId, msgId,
            "Удалить мероприятие? Оно исчезнет из публичного списка.",
            kb, ct);
    }

    private async Task HandleDeleteConfirmAsync(
        ITelegramBotClient bot, long chatId, int msgId, User from, Guid eventId, CancellationToken ct)
    {
        ApiResult r = await _api.DeleteEventAsync(from.Id, from, eventId, ct);
        if (!r.IsSuccess)
        {
            await EditAsync(bot, chatId, msgId, $"Не удалось удалить: {r.Error}", null, ct);
            return;
        }

        await EditAsync(bot, chatId, msgId, "🗑 Мероприятие удалено.", null, ct);
    }

    // ---------- helpers ----------

    private static string StatusLable(string status)
    {
        return status switch
        {
            "Draft" => "[Черновик]",
            "Published" => "[Опубликовано]",
            "Archived" => "[Архив]",
            _ => "•"
        };
    }

    private static string Truncate(string s, int max)
    {
        return s.Length <= max ? s : s[..(max - 1)] + "…";
    }

    private static async Task EditAsync(
        ITelegramBotClient bot, long chatId, int msgId, string text,
        InlineKeyboardMarkup? kb, CancellationToken ct)
    {
        try
        {
            await bot.EditMessageText(chatId, msgId, text,
                parseMode: ParseMode.Html, replyMarkup: kb, cancellationToken: ct);
        }
        catch
        {
            await bot.SendMessage(chatId, text, parseMode: ParseMode.Html, replyMarkup: kb, cancellationToken: ct);
        }
    }

    private static string Escape(string? s)
    {
        return (s ?? string.Empty).Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;");
    }
}
