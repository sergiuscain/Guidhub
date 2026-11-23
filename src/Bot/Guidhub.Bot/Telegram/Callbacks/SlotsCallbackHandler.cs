using Guidhub.Bot.Api;
using Guidhub.Bot.Api.Dtos;
using Guidhub.Bot.Telegram.Conversations;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;

namespace Guidhub.Bot.Telegram.Callbacks;

/// <summary>
/// Callback-хендлер для слотов (slot:*). Работает только с "My" слотами гида.
/// Шаг 6: список + создание через CreateSlotConversation.
/// Отмена слота (slot:cancel) появится в шаге 7 (через slot:detail).
/// </summary>
public sealed class SlotsCallbackHandler : ICallbackHandler
{
    public string Prefix => "slot";

    private readonly IGuidhubApiClient _api;
    private readonly IConversationStore _conversations;
    private readonly CreateSlotConversation _createSlot;

    public SlotsCallbackHandler(
        IGuidhubApiClient api,
        IConversationStore conversations,
        CreateSlotConversation createSlot)
    {
        _api = api;
        _conversations = conversations;
        _createSlot = createSlot;
    }

    public async Task HandleAsync(ITelegramBotClient bot, CallbackQuery cb, string[] args, CancellationToken ct)
    {
        if (cb.From is null || cb.Message is null) return;
        long chatId = cb.Message.Chat.Id;
        int msgId = cb.Message.MessageId;
        User from = cb.From;

        if (args.Length == 0) { await bot.AnswerCallbackQuery(cb.Id, cancellationToken: ct); return; }

        switch (args[0])
        {
            case "list" when args.Length >= 2 && Guid.TryParse(args[1], out Guid listEventId):
                await EditListAsync(bot, chatId, msgId, from, listEventId, ct);
                break;

            case "add" when args.Length >= 2 && Guid.TryParse(args[1], out Guid addEventId):
                await _createSlot.StartAsync(bot, chatId, from.Id, addEventId, ct);
                break;

            case "cancel" when args.Length >= 2 && Guid.TryParse(args[1], out Guid cancelSlotId):
                await ShowCancelConfirmAsync(bot, chatId, msgId, cancelSlotId, ct);
                break;

            case "cancel_confirm" when args.Length >= 2 && Guid.TryParse(args[1], out Guid confSlotId):
                await HandleCancelConfirmAsync(bot, chatId, msgId, from, confSlotId, ct);
                break;

            default:
                await bot.AnswerCallbackQuery(cb.Id, cancellationToken: ct);
                return;
        }

        await bot.AnswerCallbackQuery(cb.Id, cancellationToken: ct);
    }

    private async Task EditListAsync(
        ITelegramBotClient bot, long chatId, int msgId, User from, Guid eventId, CancellationToken ct)
    {
        ApiResult<List<SlotDto>> r = await _api.GetMyEventSlotsAsync(from.Id, from, eventId, ct);
        if (!r.IsSuccess || r.Value is null)
        {
            await EditAsync(bot, chatId, msgId, $"Не удалось загрузить слоты: {r.Error}", null, ct);
            return;
        }

        InlineKeyboardMarkup navKb = new InlineKeyboardMarkup(new[]
        {
            new[] { InlineKeyboardButton.WithCallbackData("➕ Добавить слот", $"slot:add:{eventId}") },
            new[] { InlineKeyboardButton.WithCallbackData("⬅️ К мероприятию", $"event:view:{eventId}") }
        });

        if (r.Value.Count == 0)
        {
            await EditAsync(bot, chatId, msgId, "📅 Слотов пока нет.", navKb, ct);
            return;
        }

        string lines = string.Join("\n", r.Value.Select(s => $"• {FormatSlotLabel(s)}"));
        await EditAsync(bot, chatId, msgId, $"📅 Слоты:\n{lines}", navKb, ct);
    }

    private async Task ShowCancelConfirmAsync(
        ITelegramBotClient bot, long chatId, int msgId, Guid slotId, CancellationToken ct)
    {
        InlineKeyboardMarkup kb = new InlineKeyboardMarkup(new[]
        {
            new[]
            {
                InlineKeyboardButton.WithCallbackData("Да, отменить", $"slot:cancel_confirm:{slotId}"),
                InlineKeyboardButton.WithCallbackData("Нет", "slot:noop")
            }
        });
        await EditAsync(bot, chatId, msgId,
            "Отменить слот? Клиенты не смогут записаться, слот получит статус Cancelled.",
            kb, ct);
    }

    private async Task HandleCancelConfirmAsync(
        ITelegramBotClient bot, long chatId, int msgId, User from, Guid slotId, CancellationToken ct)
    {
        ApiResult r = await _api.CancelSlotAsync(from.Id, from, slotId, ct);
        if (!r.IsSuccess)
        {
            await EditAsync(bot, chatId, msgId, $"Не удалось отменить: {r.Error}", null, ct);
            return;
        }
        await EditAsync(bot, chatId, msgId, "🗑 Слот отменён.", null, ct);
    }

    private static string FormatSlotLabel(SlotDto s)
    {
        DateTime local = s.StartsAt.AddHours(3); // показываем в МСК
        string status = s.Status switch
        {
            "Full" => " [мест нет]",
            "Past" => " [прошёл]",
            "Cancelled" => " [отменён]",
            _ => ""
        };
        int booked = s.BookedCount ?? (s.Capacity - s.AvailableSeats);
        return $"{local:dd.MM HH:mm} · {booked}/{s.Capacity}{status}";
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
}
