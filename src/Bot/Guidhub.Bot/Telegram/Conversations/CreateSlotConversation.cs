using Guidhub.Bot.Api;
using Guidhub.Bot.Api.Dtos;
using System.Globalization;
using System.Text.RegularExpressions;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;

namespace Guidhub.Bot.Telegram.Conversations;

/// <summary>
/// FSM создания слота. Стартует из SlotsCallbackHandler (slot:add:&lt;eventId&gt;).
/// Шаги: startsAt (текст) → capacity (текст) → confirm (inline).
/// Время вводится в формате "ДД.ММ.ГГГГ ЧЧ:ММ [±N]" (по умолчанию +3). Отправляем в UTC.
/// </summary>
public sealed class CreateSlotConversation : IConversationHandler
{
    public const string Id = "create_slot";
    public const string CallbackPrefix = "csl";

    public const string StepStartsAt = "startsAt";
    public const string StepCapacity = "capacity";
    public const string StepConfirm = "confirm";

    public string ConversationId => Id;

    private readonly IGuidhubApiClient _api;
    private readonly IConversationStore _store;

    public CreateSlotConversation(IGuidhubApiClient api, IConversationStore store)
    {
        _api = api;
        _store = store;
    }

    public bool CanSkip(ConversationState state)
    {
        return false;
    }

    public Task HandleSkipAsync(
        ITelegramBotClient bot, Message? editFrom, long chatId, long telegramId,
        ConversationState state, CancellationToken ct)
    {
        return Task.CompletedTask;
    }

    // ---------- старт ----------

    public async Task StartAsync(
        ITelegramBotClient bot, long chatId, long telegramId, Guid eventId, CancellationToken ct)
    {
        ConversationState state = _store.Start(telegramId, Id, StepStartsAt);
        state.Data["eventId"] = eventId;
        await PromptStartsAtAsync(bot, chatId, state, ct);
    }

    // ---------- текстовые шаги ----------

    public async Task HandleStepAsync(
        ITelegramBotClient bot, Message msg, ConversationState state, CancellationToken ct)
    {
        User? tgUser = msg.From;
        if (tgUser is null) return;
        long chatId = msg.Chat.Id;
        string text = msg.Text?.Trim() ?? string.Empty;
        await RemovePromptMarkupAsync(bot, chatId, state, ct);

        switch (state.Step)
        {
            case StepStartsAt:
                if (!TryParseLocalDateTime(text, out DateTime utc))
                {
                    await PromptStartsAtErrorAsync(bot, chatId, state, ct);
                    return;
                }
                state.Data["startsAtUtc"] = utc;
                state.Step = StepCapacity;
                await PromptCapacityAsync(bot, chatId, state, ct);
                return;

            case StepCapacity:
                if (!int.TryParse(text, out int cap) || cap < 1 || cap > 1000)
                {
                    await bot.SendMessage(chatId, "Количество мест — целое число от 1 до 1000. Ещё раз:", cancellationToken: ct);
                    return;
                }
                state.Data["capacity"] = cap;
                state.Step = StepConfirm;
                await SendConfirmAsync(bot, chatId, state, ct);
                return;

            default:
                await bot.SendMessage(chatId, "Нажмите кнопку ниже.", cancellationToken: ct);
                return;
        }
    }

    // ---------- callback'и (csl:*) ----------

    public async Task HandleCallbackAsync(
        ITelegramBotClient bot, CallbackQuery cb, ConversationState state, CancellationToken ct)
    {
        if (cb.From is null || cb.Message is null || string.IsNullOrEmpty(cb.Data)) return;
        long chatId = cb.Message.Chat.Id;
        int msgId = cb.Message.MessageId;

        string[] parts = cb.Data.Split(':');
        if (parts.Length < 2) return;

        switch (parts[1])
        {
            case "create":
                await FinishAsync(bot, chatId, cb.From.Id, state, ct);
                return;

            case "retry":
                // Повторный проход по всем полям
                state.Data.Clear();
                state.Step = StepStartsAt;
                state.PromptMessageId = null;
                await EditAsync(bot, chatId, msgId, "Повторный ввод. Введите дату и время:", null, ct);
                state.Step = StepStartsAt;
                await PromptStartsAtAsync(bot, chatId, state, ct);
                return;

            case "cancel":
                _store.Clear(cb.From.Id);
                await EditAsync(bot, chatId, msgId, "Создание слота отменено.", null, ct);
                return;
        }
    }

    // ---------- подтверждение и финал ----------

    private async Task SendConfirmAsync(
        ITelegramBotClient bot, long chatId, ConversationState state, CancellationToken ct)
    {
        DateTime utc = (DateTime)state.Data["startsAtUtc"]!;
        DateTime local = utc.AddHours(3); // для отображения в МСК
        int cap = (int)state.Data["capacity"]!;

        string text =
            "Проверьте данные слота:\n" +
            $"Дата и время: <b>{local:dd.MM.yyyy HH:mm}</b> (МСК)\n" +
            $"Мест: <b>{cap}</b>";

        InlineKeyboardMarkup kb = new InlineKeyboardMarkup(new[]
        {
            new[]
            {
                InlineKeyboardButton.WithCallbackData("✅ Создать", "csl:create"),
                InlineKeyboardButton.WithCallbackData("🔁 Повторить", "csl:retry")
            },
            new[] { InlineKeyboardButton.WithCallbackData("❌ Отмена", "csl:cancel") }
        });
        Message sent = await bot.SendMessage(chatId, text, parseMode: ParseMode.Html, replyMarkup: kb, cancellationToken: ct);
        state.PromptMessageId = sent.MessageId;
    }

    private async Task FinishAsync(
        ITelegramBotClient bot, long chatId, long telegramId, ConversationState state, CancellationToken ct)
    {
        Guid eventId = (Guid)state.Data["eventId"]!;
        CreateSlotRequest req = new CreateSlotRequest(
            StartsAt: ((DateTime)state.Data["startsAtUtc"]!).ToUniversalTime(),
            Capacity: (int)state.Data["capacity"]!);

        ApiResult<CreateSlotResponse> r = await _api.CreateSlotAsync(telegramId, null, eventId, req, ct);
        _store.Clear(telegramId);

        if (!r.IsSuccess || r.Value is null)
        {
            await bot.SendMessage(chatId, $"Не удалось создать слот: {r.Error}", cancellationToken: ct);
            return;
        }

        await bot.SendMessage(chatId,
            $"✅ Слот создан (id: <code>{r.Value.SlotId}</code>).",
            parseMode: ParseMode.Html, cancellationToken: ct);
    }

    // ---------- prompts ----------

    private static async Task PromptStartsAtAsync(
        ITelegramBotClient bot, long chatId, ConversationState state, CancellationToken ct)
    {
        InlineKeyboardMarkup kb = new InlineKeyboardMarkup(new[]
        {
            new[] { InlineKeyboardButton.WithCallbackData("❌ Отмена", "csl:cancel") }
        });
        Message sent = await bot.SendMessage(chatId,
            "Введите дату и время: <code>ДД.ММ.ГГГГ ЧЧ:ММ</code> (например, <code>22.12.2026 18:30</code>).\n" +
            "Можно указать сдвиг часового пояса: <code>22.12.2026 18:30 +3</code>. По умолчанию — <b>+3</b> (МСК).",
            parseMode: ParseMode.Html, replyMarkup: kb, cancellationToken: ct);
        state.PromptMessageId = sent.MessageId;
    }

    private static async Task PromptStartsAtErrorAsync(
        ITelegramBotClient bot, long chatId, ConversationState state, CancellationToken ct)
    {
        await bot.SendMessage(chatId,
            "Не понял дату. Формат: <code>ДД.ММ.ГГГГ ЧЧ:ММ</code> или <code>ДД.ММ.ГГГГ ЧЧ:ММ +3</code>. Ещё раз:",
            parseMode: ParseMode.Html, cancellationToken: ct);
    }

    private static async Task PromptCapacityAsync(
        ITelegramBotClient bot, long chatId, ConversationState state, CancellationToken ct)
    {
        InlineKeyboardMarkup kb = new InlineKeyboardMarkup(new[]
        {
            new[] { InlineKeyboardButton.WithCallbackData("❌ Отмена", "csl:cancel") }
        });
        Message sent = await bot.SendMessage(chatId, "Сколько мест? (целое число, например 10):",
            replyMarkup: kb, cancellationToken: ct);
        state.PromptMessageId = sent.MessageId;
    }

    // ---------- парсинг даты ----------

    // "22.12.2026 18:30" или "22.12.2026 18:30 +3"
    private static readonly Regex DateTimeRegex = new(
        @"^\s*(?<date>\d{1,2}\.\d{1,2}\.\d{4})\s+(?<time>\d{1,2}:\d{2})(?:\s+(?<tz>[+-]\d{1,2}))?\s*$",
        RegexOptions.Compiled);

    private static bool TryParseLocalDateTime(string input, out DateTime utc)
    {
        utc = default;
        Match m = DateTimeRegex.Match(input);
        if (!m.Success) return false;

        if (!DateTime.TryParseExact(
                $"{m.Groups["date"].Value} {m.Groups["time"].Value}",
                "dd.MM.yyyy H:mm", CultureInfo.InvariantCulture,
                DateTimeStyles.None, out DateTime local)) return false;

        int offsetHours = 3; // по умолчанию МСК
        if (m.Groups["tz"].Success)
        {
            if (!int.TryParse(m.Groups["tz"].Value, NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture, out offsetHours))
                return false;
        }

        utc = DateTime.SpecifyKind(local.AddHours(-offsetHours), DateTimeKind.Utc);
        return true;
    }

    // ---------- helpers ----------

    private static async Task RemovePromptMarkupAsync(
        ITelegramBotClient bot, long chatId, ConversationState state, CancellationToken ct)
    {
        if (state.PromptMessageId is not { } id) return;
        try { await bot.EditMessageReplyMarkup(chatId, id, replyMarkup: null, cancellationToken: ct); }
        catch { }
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
