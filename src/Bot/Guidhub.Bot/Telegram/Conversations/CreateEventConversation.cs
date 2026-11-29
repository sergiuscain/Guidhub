using Guidhub.Bot.Api;
using Guidhub.Bot.Api.Dtos;
using System.Globalization;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;

namespace Guidhub.Bot.Telegram.Conversations;

/// <summary>
/// FSM создания мероприятия.
/// Шаги: title → description → price → departurePoint → duration → country → region → city → location → paymentType → [prepaymentAmount] → confirm.
/// Текстовые шаги — в HandleStepAsync. Шаги-выборы — в HandleCallbackAsync (callback'и с префиксом "cev:").
/// Черновик живёт в ConversationState.Data, в БД ничего не пишется до финального "✅ Создать".
/// </summary>
public sealed class CreateEventConversation : IConversationHandler
{
    public const string Id = "create_event";
    public const string CallbackPrefix = "cev";

    // Имена шагов (они же ключи в Data)
    private const string StepTitle = "title";
    private const string StepDescription = "description";
    private const string StepPrice = "price";
    private const string StepDeparture = "departurePoint";
    private const string StepDuration = "durationExcursion";
    private const string StepCountry = "country";
    private const string StepRegion = "region";
    private const string StepCity = "city";
    private const string StepLocation = "location";
    private const string StepPaymentType = "paymentType";
    private const string StepPrepayment = "prepaymentAmount";
    private const string StepConfirm = "confirm";

    public string ConversationId => Id;

    private readonly IGuidhubApiClient _api;
    private readonly IConversationStore _store;

    public CreateEventConversation(IGuidhubApiClient api, IConversationStore store)
    {
        _api = api;
        _store = store;
    }

    // Пропуск: только опциональные поля
    public bool CanSkip(ConversationState state)
    {
        return state.Step is StepDuration;
    }

    public Task HandleSkipAsync(
        ITelegramBotClient bot, Message? editFrom, long chatId, long telegramId,
        ConversationState state, CancellationToken ct)
    {
        if (state.Step == StepDuration)
        {
            state.Data[StepDuration] = null;
            state.Step = StepCountry;
            return SendCountryPickerAsync(bot, chatId, telegramId, state, ct);
        }
        return Task.CompletedTask;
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
            case StepTitle:
                if (text.Length < 3) { await bot.SendMessage(chatId, "Название слишком короткое. Ещё раз:", cancellationToken: ct); return; }
                state.Data[StepTitle] = text;
                state.Step = StepDescription;
                await PromptAsync(bot, chatId, state, "Введите описание мероприятия:", ct);
                return;

            case StepDescription:
                if (text.Length < 10) { await bot.SendMessage(chatId, "Описание слишком короткое (мин. 10). Ещё раз:", cancellationToken: ct); return; }
                state.Data[StepDescription] = text;
                state.Step = StepPrice;
                await PromptAsync(bot, chatId, state, "Введите цену в рублях (например, 1500):", ct);
                return;

            case StepPrice:
                if (!TryParseDecimal(text, out decimal price) || price <= 0)
                {
                    await bot.SendMessage(chatId, "Цена должна быть положительным числом. Ещё раз:", cancellationToken: ct);
                    return;
                }
                state.Data[StepPrice] = price;
                state.Step = StepDeparture;
                await PromptAsync(bot, chatId, state, "Введите место сбора (departure point):", ct);
                return;

            case StepDeparture:
                if (text.Length < 3) { await bot.SendMessage(chatId, "Слишком коротко. Ещё раз:", cancellationToken: ct); return; }
                state.Data[StepDeparture] = text;
                state.Step = StepDuration;
                await PromptWithSkipAsync(bot, chatId, state,
                    "Введите длительность (например: «Около 2 часов»). Или ⏭ Пропустить:", ct);
                return;

            case StepDuration:
                state.Data[StepDuration] = string.IsNullOrWhiteSpace(text) ? null : text;
                state.Step = StepCountry;
                await SendCountryPickerAsync(bot, chatId, tgUser.Id, state, ct);
                return;

            case StepPrepayment:
                if (!TryParseDecimal(text, out decimal pre) || pre <= 0)
                {
                    await bot.SendMessage(chatId, "Сумма предоплаты должна быть положительным числом. Ещё раз:", cancellationToken: ct);
                    return;
                }
                state.Data[StepPrepayment] = pre;
                state.Step = StepConfirm;
                await SendConfirmAsync(bot, chatId, tgUser, state, ct);
                return;

            default:
                // Сюда попадаем, если шаг — выбор через inline, а юзер прислал текст
                await bot.SendMessage(chatId, "Выберите вариант кнопкой ниже.", cancellationToken: ct);
                return;
        }
    }

    // ---------- шаги-выборы (inline) ----------

    /// <summary>
    /// Обрабатывает callback'и "cev:*". Вызывается из UpdateRouter, когда есть активный FSM
    /// и callback-данные начинаются с CallbackPrefix.
    /// </summary>
    public async Task HandleCallbackAsync(
        ITelegramBotClient bot, CallbackQuery cb, ConversationState state, CancellationToken ct)
    {
        if (cb.From is null || cb.Message is null || string.IsNullOrEmpty(cb.Data)) return;
        long chatId = cb.Message.Chat.Id;
        int msgId = cb.Message.MessageId;
        string[] parts = cb.Data.Split(':');   // ["cev", "<действие>", "<аргумент>"?]

        if (parts.Length < 2) return;
        string action = parts[1];

        switch (action)
        {
            case "country" when parts.Length >= 3 && Guid.TryParse(parts[2], out Guid countryId):
                state.Data["countryId"] = countryId;
                state.Data["countryName"] = parts.Length >= 4 ? parts[3] : null;
                state.Step = StepRegion;
                await SendRegionPickerAsync(bot, chatId, msgId, cb.From.Id, state, countryId, ct);
                return;

            case "region" when parts.Length >= 3 && Guid.TryParse(parts[2], out Guid regionId):
                state.Data["regionId"] = regionId;
                state.Step = StepCity;
                await SendCityPickerAsync(bot, chatId, msgId, cb.From.Id, state, regionId, ct);
                return;

            case "city" when parts.Length >= 3 && Guid.TryParse(parts[2], out Guid cityId):
                state.Data["cityId"] = cityId;
                state.Step = StepLocation;
                await SendLocationPickerAsync(bot, chatId, msgId, cb.From.Id, state, cityId, ct);
                return;

            case "location" when parts.Length >= 3 && Guid.TryParse(parts[2], out Guid locId):
                state.Data["locationId"] = locId;
                state.Step = StepPaymentType;
                await SendPaymentPickerAsync(bot, chatId, msgId, state, ct);
                return;

            case "payment" when parts.Length >= 3:
                string pt = parts[2]; // Full | Prepayment | PaidLocally
                state.Data[StepPaymentType] = pt;
                if (pt == "Prepayment")
                {
                    state.Step = StepPrepayment;
                    await EditAsync(bot, chatId, msgId,
                        "Введите сумму предоплаты в рублях (например, 500):", null, ct);
                }
                else
                {
                    state.Step = StepConfirm;
                    await SendConfirmEditAsync(bot, chatId, msgId, cb.From, state, ct);
                }
                return;

            case "back":
                await HandleBackAsync(bot, chatId, msgId, cb.From, state, ct);
                return;

            case "confirm":
                await FinishAsync(bot, chatId, cb.From.Id, state, ct);
                return;

            case "cancel":
                _store.Clear(cb.From.Id);
                await EditAsync(bot, chatId, msgId, "Создание отменено.", null, ct);
                return;
            case "retry":
                state.Data.Clear();
                state.Step = StepTitle;
                state.PromptMessageId = null;
                await EditAsync(bot, chatId, msgId, "Повторный ввод. Введите название:", null, ct);
                return;
        }
    }

    /// <summary>Назад по шагам выбора (только для inline-этапов).</summary>
    private async Task HandleBackAsync(
        ITelegramBotClient bot, long chatId, int msgId, User from, ConversationState state, CancellationToken ct)
    {
        switch (state.Step)
        {
            case StepRegion:
                state.Step = StepCountry;
                await SendCountryPickerEditAsync(bot, chatId, msgId, from, state, ct);
                return;
            case StepCity:
                state.Step = StepRegion;
                Guid countryId = (Guid)(state.Data["countryId"] ?? 0);
                await SendRegionPickerAsync(bot, chatId, msgId, from.Id, state, countryId, ct);
                return;
            case StepLocation:
                state.Step = StepCity;
                Guid regionId = (Guid)(state.Data["regionId"] ?? 0);
                await SendCityPickerAsync(bot, chatId, msgId, from.Id, state, regionId, ct);
                return;
            case StepPaymentType:
                state.Step = StepLocation;
                Guid cityId = (Guid)(state.Data["cityId"] ?? 0);
                await SendLocationPickerAsync(bot, chatId, msgId, from.Id, state, cityId, ct);
                return;
        }
    }

    // ---------- пикеры ----------

    private Task SendCountryPickerAsync(
        ITelegramBotClient bot, long chatId, long telegramId, ConversationState state, CancellationToken ct)
    {
        return SendCountryPickerImplAsync(bot, chatId, msgId: null, telegramId, state, ct);
    }

    private async Task SendCountryPickerEditAsync(
        ITelegramBotClient bot, long chatId, int msgId, User from, ConversationState state, CancellationToken ct)
    {
        await SendCountryPickerImplAsync(bot, chatId, msgId, from.Id, state, ct);
    }

    private async Task SendCountryPickerImplAsync(
        ITelegramBotClient bot, long chatId, int? msgId, long telegramId, ConversationState state, CancellationToken ct)
    {
        ApiResult<List<CountryDto>> r = await _api.GetCountriesAsync(telegramId, null, ct);
        if (!r.IsSuccess || r.Value is null)
        {
            await bot.SendMessage(chatId, $"Не удалось загрузить страны: {r.Error}", cancellationToken: ct);
            return;
        }
        List<InlineKeyboardButton[]> rows = r.Value.Select(c => new[] { InlineKeyboardButton.WithCallbackData(c.Name, $"cev:country:{c.Id}") }).ToList();
        rows.Add(new[] { InlineKeyboardButton.WithCallbackData("❌ Отмена", "cev:cancel") });
        InlineKeyboardMarkup kb = new InlineKeyboardMarkup(rows);
        await SendOrEditAsync(bot, chatId, msgId, "Выберите страну:", kb, ct);
    }

    private async Task SendRegionPickerAsync(
        ITelegramBotClient bot, long chatId, int msgId, long telegramId, ConversationState state, Guid countryId, CancellationToken ct)
    {
        ApiResult<List<RegionDto>> r = await _api.GetRegionsAsync(telegramId, null, countryId, ct);
        if (!r.IsSuccess || r.Value is null) { await EditAsync(bot, chatId, msgId, $"Ошибка: {r.Error}", null, ct); return; }
        if (r.Value.Count == 0) { await EditAsync(bot, chatId, msgId, "В этой стране нет регионов.", null, ct); return; }

        List<InlineKeyboardButton[]> rows = r.Value.Select(x => new[] { InlineKeyboardButton.WithCallbackData(x.Name, $"cev:region:{x.Id}") }).ToList();
        rows.Add(new[] { InlineKeyboardButton.WithCallbackData("⬅️ Назад", "cev:back") });
        rows.Add(new[] { InlineKeyboardButton.WithCallbackData("❌ Отмена", "cev:cancel") });
        await EditAsync(bot, chatId, msgId, "Выберите регион:", new InlineKeyboardMarkup(rows), ct);
    }

    private async Task SendCityPickerAsync(
        ITelegramBotClient bot, long chatId, int msgId, long telegramId, ConversationState state, Guid regionId, CancellationToken ct)
    {
        ApiResult<List<CityDto>> r = await _api.GetCitiesAsync(telegramId, null, regionId, ct);
        if (!r.IsSuccess || r.Value is null) { await EditAsync(bot, chatId, msgId, $"Ошибка: {r.Error}", null, ct); return; }
        if (r.Value.Count == 0) { await EditAsync(bot, chatId, msgId, "В этом регионе нет городов.", null, ct); return; }

        List<InlineKeyboardButton[]> rows = r.Value.Select(x => new[] { InlineKeyboardButton.WithCallbackData(x.Name, $"cev:city:{x.Id}") }).ToList();
        rows.Add(new[] { InlineKeyboardButton.WithCallbackData("⬅️ Назад", "cev:back") });
        rows.Add(new[] { InlineKeyboardButton.WithCallbackData("❌ Отмена", "cev:cancel") });
        await EditAsync(bot, chatId, msgId, "Выберите город:", new InlineKeyboardMarkup(rows), ct);
    }

    private async Task SendLocationPickerAsync(
        ITelegramBotClient bot, long chatId, int msgId, long telegramId, ConversationState state, Guid cityId, CancellationToken ct)
    {
        ApiResult<List<LocationDto>> r = await _api.GetLocationsAsync(telegramId, null, cityId, ct);
        if (!r.IsSuccess || r.Value is null) { await EditAsync(bot, chatId, msgId, $"Ошибка: {r.Error}", null, ct); return; }
        if (r.Value.Count == 0) { await EditAsync(bot, chatId, msgId, "В этом городе нет локаций. Выберите другой город.", null, ct); return; }

        List<InlineKeyboardButton[]> rows = r.Value.Select(x => new[] { InlineKeyboardButton.WithCallbackData(x.Name, $"cev:location:{x.Id}") }).ToList();
        rows.Add(new[] { InlineKeyboardButton.WithCallbackData("⬅️ Назад", "cev:back") });
        rows.Add(new[] { InlineKeyboardButton.WithCallbackData("❌ Отмена", "cev:cancel") });
        await EditAsync(bot, chatId, msgId, "Выберите локацию:", new InlineKeyboardMarkup(rows), ct);
    }

    private async Task SendPaymentPickerAsync(
        ITelegramBotClient bot, long chatId, int msgId, ConversationState state, CancellationToken ct)
    {
        InlineKeyboardMarkup kb = new InlineKeyboardMarkup(new[]
        {
            new[] { InlineKeyboardButton.WithCallbackData("Полная оплата", "cev:payment:Full") },
            new[] { InlineKeyboardButton.WithCallbackData("Предоплата", "cev:payment:Prepayment") },
            new[] { InlineKeyboardButton.WithCallbackData("Оплата на месте", "cev:payment:PaidLocally") },
            new[] { InlineKeyboardButton.WithCallbackData("⬅️ Назад", "cev:back") },
            new[] { InlineKeyboardButton.WithCallbackData("❌ Отмена", "cev:cancel") }
        });
        await EditAsync(bot, chatId, msgId, "Тип оплаты:", kb, ct);
    }

    // ---------- подтверждение и финал ----------

    private async Task SendConfirmAsync(
        ITelegramBotClient bot, long chatId, User from, ConversationState state, CancellationToken ct)
    {
        string text = BuildSummary(state);
        InlineKeyboardMarkup kb = new InlineKeyboardMarkup(new[]
        {
            new[]
            {
                InlineKeyboardButton.WithCallbackData("✅ Создать", "cev:confirm"),
                InlineKeyboardButton.WithCallbackData("🔁 Повторить", "cev:retry")
            },
            new[] { InlineKeyboardButton.WithCallbackData("❌ Отмена", "cev:cancel") }
        });
        await bot.SendMessage(chatId, text, parseMode: ParseMode.Html, replyMarkup: kb, cancellationToken: ct);
    }

    private async Task SendConfirmEditAsync(
        ITelegramBotClient bot, long chatId, int msgId, User from, ConversationState state, CancellationToken ct)
    {
        string text = BuildSummary(state);
        InlineKeyboardMarkup kb = new InlineKeyboardMarkup(new[]
        {
            new[] { InlineKeyboardButton.WithCallbackData("✅ Создать", "cev:confirm") },
            new[] { InlineKeyboardButton.WithCallbackData("❌ Отмена", "cev:cancel") }
        });
        await EditAsync(bot, chatId, msgId, text, kb, ct);
    }

    private async Task FinishAsync(
        ITelegramBotClient bot, long chatId, long telegramId, ConversationState state, CancellationToken ct)
    {
        // Собираем CreateEventRequest из Data
        CreateEventRequest req = new CreateEventRequest(
            CountryId: (Guid)(state.Data["countryId"] ?? 0),
            RegionId: (Guid)(state.Data["regionId"] ?? 0),
            CityId: (Guid)(state.Data["cityId"] ?? 0),
            LocationId: (Guid)(state.Data["locationId"] ?? Guid.Empty),
            Title: (string)(state.Data[StepTitle] ?? ""),
            Description: (string)(state.Data[StepDescription] ?? ""),
            Price: (decimal)(state.Data[StepPrice] ?? 0m),
            DeparturePoint: (string)(state.Data[StepDeparture] ?? ""),
            DurationExcursion: state.Data.TryGetValue(StepDuration, out object? d) ? d as string : null,
            CoverPhotoUrl: null,
            PaymentType: (string)(state.Data[StepPaymentType] ?? "Full"),
            PrepaymentAmount: state.Data.TryGetValue(StepPrepayment, out object? p) ? p as decimal? : null);

        ApiResult<CreateEventResponse> r = await _api.CreateEventAsync(telegramId, null, req, ct);
        _store.Clear(telegramId);

        if (!r.IsSuccess || r.Value is null)
        {
            await bot.SendMessage(chatId, $"Не удалось создать: {r.Error}", cancellationToken: ct);
            return;
        }

        await bot.SendMessage(chatId,
            $"✅ Мероприятие создано (id: <code>{r.Value.EventId}</code>).\n" +
            "Статус: [Черновик]. Опубликовать можно в «🎫 Мои мероприятия».",
            parseMode: ParseMode.Html, cancellationToken: ct);
    }

    private static string BuildSummary(ConversationState s)
    {
        string pay = (string?)s.Data.GetValueOrDefault(StepPaymentType) switch
        {
            "Full" => "полная оплата",
            "Prepayment" => $"предоплата {s.Data.GetValueOrDefault(StepPrepayment)} ₽",
            "PaidLocally" => "оплата на месте",
            _ => "—"
        };
        return
            $"Проверьте данные:\n\n" +
            $"<b>{Escape((string?)s.Data.GetValueOrDefault(StepTitle))}</b>\n" +
            $"{Escape((string?)s.Data.GetValueOrDefault(StepDescription))}\n\n" +
            $"Цена: {s.Data.GetValueOrDefault(StepPrice)} ₽ ({Escape(pay)})\n" +
            $"Место сбора: {Escape((string?)s.Data.GetValueOrDefault(StepDeparture))}\n" +
            $"Длительность: {Escape((string?)s.Data.GetValueOrDefault(StepDuration) ?? "—")}\n" +
            $"Страна/регион/город: {s.Data.GetValueOrDefault("countryId")}/{s.Data.GetValueOrDefault("regionId")}/{s.Data.GetValueOrDefault("cityId")}";
    }

    // ---------- helpers ----------

    private static bool TryParseDecimal(string s, out decimal v)
    {
        return decimal.TryParse(s.Replace(',', '.'), NumberStyles.Number, CultureInfo.InvariantCulture, out v);
    }

    private static async Task PromptAsync(
        ITelegramBotClient bot, long chatId, ConversationState state, string text, CancellationToken ct)
    {
        InlineKeyboardMarkup kb = new InlineKeyboardMarkup(new[]
        {
            new[] { InlineKeyboardButton.WithCallbackData("❌ Отмена", "cev:cancel") }
        });
        Message sent = await bot.SendMessage(chatId, text, replyMarkup: kb, cancellationToken: ct);
        state.PromptMessageId = sent.MessageId;
    }

    private static async Task PromptWithSkipAsync(
        ITelegramBotClient bot, long chatId, ConversationState state, string text, CancellationToken ct)
    {
        InlineKeyboardMarkup kb = new InlineKeyboardMarkup(new[]
        {
            new[] { InlineKeyboardButton.WithCallbackData("⏭ Пропустить", "conversation:skip") },
            new[] { InlineKeyboardButton.WithCallbackData("❌ Отмена", "cev:cancel") }
        });
        Message sent = await bot.SendMessage(chatId, text, replyMarkup: kb, cancellationToken: ct);
        state.PromptMessageId = sent.MessageId;
    }

    private static async Task RemovePromptMarkupAsync(
        ITelegramBotClient bot, long chatId, ConversationState state, CancellationToken ct)
    {
        if (state.PromptMessageId is not { } id) return;
        try { await bot.EditMessageReplyMarkup(chatId, id, replyMarkup: null, cancellationToken: ct); }
        catch { /* ignore */ }
    }

    private static async Task SendOrEditAsync(
        ITelegramBotClient bot, long chatId, int? msgId, string text,
        InlineKeyboardMarkup? kb, CancellationToken ct)
    {
        if (msgId is { } id)
        {
            try
            {
                await bot.EditMessageText(chatId, id, text, parseMode: ParseMode.Html, replyMarkup: kb, cancellationToken: ct);
                return;
            }
            catch { /* fallthrough */ }
        }
        await bot.SendMessage(chatId, text, parseMode: ParseMode.Html, replyMarkup: kb, cancellationToken: ct);
    }

    private static Task EditAsync(
        ITelegramBotClient bot, long chatId, int msgId, string text,
        InlineKeyboardMarkup? kb, CancellationToken ct)
    {
        return SendOrEditAsync(bot, chatId, msgId, text, kb, ct);
    }

    private static string Escape(string? s)
    {
        return (s ?? string.Empty).Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;");
    }
}
