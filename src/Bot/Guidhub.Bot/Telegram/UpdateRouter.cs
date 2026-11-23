using Guidhub.Bot.Api;
using Guidhub.Bot.Api.Dtos;
using Guidhub.Bot.Telegram.Callbacks;
using Guidhub.Bot.Telegram.Conversations;
using Guidhub.Bot.Telegram.Keyboards;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;

namespace Guidhub.Bot.Telegram;

public interface IUpdateRouter
{
    Task HandleAsync(ITelegramBotClient bot, Update update, CancellationToken ct);
}

public sealed class UpdateRouter : IUpdateRouter
{
    private readonly IGuidhubApiClient _api;
    private readonly IConversationStore _conversations;
    private readonly IReadOnlyList<IConversationHandler> _conversationHandlers;
    private readonly CallbackRouter _callbacks;
    private readonly GeographyCallbackHandler _geo;
    private readonly EventsCallbackHandler _events;
    private readonly ILogger<UpdateRouter> _log;

    public UpdateRouter(
        IGuidhubApiClient api,
        IConversationStore conversations,
        IEnumerable<IConversationHandler> conversationHandlers,
        CallbackRouter callbacks,
        GeographyCallbackHandler geo,
        EventsCallbackHandler events,
        ILogger<UpdateRouter> log)
    {
        _api = api;
        _conversations = conversations;
        _conversationHandlers = conversationHandlers.ToList();
        _callbacks = callbacks;
        _geo = geo;
        _events = events;
        _log = log;
    }

    public async Task HandleAsync(ITelegramBotClient bot, Update update, CancellationToken ct)
    {
        try
        {
            switch (update.Type)
            {
                case UpdateType.Message when update.Message is { Text: { } text } msg:
                    await HandleMessageAsync(bot, msg, text, ct);
                    break;

                case UpdateType.CallbackQuery when update.CallbackQuery is { } cb:
                    {
                        // Если у пользователя активен FSM и callback относится к этому FSM —
                        // отдаём его HandleCallbackAsync. Иначе — в общий CallbackRouter.
                        if (cb.From is not null
                            && cb.Data is not null
                            && _conversations.TryGet(cb.From.Id, out ConversationState? fsm))
                        {
                            IConversationHandler? handler = _conversationHandlers
                                .FirstOrDefault(h => h.ConversationId == fsm.ConversationId);

                            if (handler is not null && IsFsmCallback(cb.Data, fsm.ConversationId))
                            {
                                await handler.HandleCallbackAsync(bot, cb, fsm, ct);
                                await bot.AnswerCallbackQuery(cb.Id, cancellationToken: ct);
                                return;
                            }
                        }

                        await _callbacks.HandleAsync(bot, cb, ct);
                        break;
                    }
            }
        }
        catch (Exception ex)
        {
            _log.LogError(ex, "Unhandled error in UpdateRouter");
        }
    }

    /// <summary>
    /// Проверяет, относится ли callback к FSM с указанным ConversationId.
    /// Каждый FSM имеет свой CallbackPrefix (cev:, csl:). "conversation:" (skip/cancel) — общий,
    /// обрабатывается ConversationCallbackHandler, а не FSM.
    /// </summary>
    private static bool IsFsmCallback(string data, string conversationId)
    {
        return conversationId switch
        {
            CreateEventConversation.Id => data.StartsWith(CreateEventConversation.CallbackPrefix + ":"),
            CreateSlotConversation.Id => data.StartsWith(CreateSlotConversation.CallbackPrefix + ":"),
            _ => false
        };
    }

    private async Task HandleMessageAsync(
        ITelegramBotClient bot, Message msg, string text, CancellationToken ct)
    {
        long chatId = msg.Chat.Id;
        User? from = msg.From;
        if (from is null) return;
        long telegramId = from.Id;
        string trimmed = text.Trim();

        // 0) Reply-кнопки — приоритет над FSM
        switch (trimmed)
        {
            case ReplyKeyboards.ProfileButton:
                _conversations.Clear(telegramId);
                await HandleProfileCardAsync(bot, chatId, from, ct);
                return;

            case ReplyKeyboards.BecomeGuideButton:
                _conversations.Clear(telegramId);
                await HandleBecomeGuideAsync(bot, chatId, from, ct);
                return;

            case ReplyKeyboards.GeographyButton:
                _conversations.Clear(telegramId);
                await _geo.SendCountriesAsync(bot, chatId, from, ct);
                return;

            case ReplyKeyboards.MyEventsButton:
                _conversations.Clear(telegramId);
                await _events.SendListAsync(bot, chatId, from, ct);
                return;

            case ReplyKeyboards.BookingsButton:
                _conversations.Clear(telegramId);
                await bot.SendMessage(chatId, "📅 Раздел «Заявки» в разработке.", cancellationToken: ct);
                return;

            case ReplyKeyboards.HelpButton:
                _conversations.Clear(telegramId);
                await SendHelpAsync(bot, chatId, from, ct);
                return;
        }

        // 1) FSM
        if (_conversations.TryGet(telegramId, out ConversationState? state))
        {
            if (trimmed == "/cancel")
            {
                _conversations.Clear(telegramId);
                await bot.SendMessage(chatId, "Отменено.", cancellationToken: ct);
                return;
            }

            IConversationHandler? handler = _conversationHandlers.FirstOrDefault(h => h.ConversationId == state.ConversationId);
            if (handler is not null)
            {
                await handler.HandleStepAsync(bot, msg, state, ct);
                return;
            }

            _conversations.Clear(telegramId);
        }

        // 2) Команды (fallback)
        if (trimmed.StartsWith('/'))
        {
            int space = trimmed.IndexOf(' ');
            string command = space < 0 ? trimmed : trimmed[..space];
            string payload = space < 0 ? string.Empty : trimmed[(space + 1)..].Trim();

            switch (command)
            {
                case "/start":
                    await HandleStartAsync(bot, chatId, from, payload, ct);
                    return;
                case "/help":
                    await SendHelpAsync(bot, chatId, from, ct);
                    return;
                case "/ping":
                    await HandlePingAsync(bot, chatId, from, ct);
                    return;
                case "/me":
                    await HandleProfileCardAsync(bot, chatId, from, ct);
                    return;
                case "/profile":
                    await StartEditFieldAsync(bot, chatId, telegramId, EditProfileConversation.StepFirstName,
                        "Введите имя:", ct);
                    return;
                case "/privacy":
                    await SendPrivacyButtonsAsync(bot, chatId, from, ct);
                    return;
                case "/delete_me":
                    await SendDeleteButtonsAsync(bot, chatId, ct);
                    return;
                default:
                    await SendMenuAsync(bot, chatId, from, "Неизвестная команда. Используйте кнопки ниже.", ct);
                    return;
            }
        }

        await SendMenuAsync(bot, chatId, from, "Используйте кнопки ниже.", ct);
    }

    // ---------- экраны ----------

    private async Task HandleStartAsync(
        ITelegramBotClient bot, long chatId, global::Telegram.Bot.Types.User from, string payload, CancellationToken ct)
    {
        if (!string.IsNullOrEmpty(payload))
        {
            _log.LogInformation("Start payload from tg {TgId}: {Payload}", from.Id, payload);
            await bot.SendMessage(chatId,
                $"Привет, {from.FirstName}! Payload: <code>{payload}</code>\nЭтот сценарий скоро появится.",
                parseMode: ParseMode.Html, cancellationToken: ct);
            return;
        }

        await SendMenuAsync(bot, chatId, from,
            $"Привет, {from.FirstName}! Я GuidHub.\nВыберите действие:", ct);
    }

    private async Task SendMenuAsync(
        ITelegramBotClient bot, long chatId, global::Telegram.Bot.Types.User from, string text, CancellationToken ct)
    {
        ApiResult<MeDto> me = await _api.GetMeAsync(from.Id, from, ct);
        ReplyKeyboardMarkup kb = me.IsSuccess && me.Value is not null
            ? ReplyKeyboards.Build(me.Value)
            : ReplyKeyboards.Fallback();
        await bot.SendMessage(chatId, text, replyMarkup: kb, cancellationToken: ct);
    }

    private async Task SendHelpAsync(
        ITelegramBotClient bot, long chatId, global::Telegram.Bot.Types.User from, CancellationToken ct)
    {
        ApiResult<MeDto> me = await _api.GetMeAsync(from.Id, from, ct);
        ReplyKeyboardMarkup kb = me.IsSuccess && me.Value is not null
            ? ReplyKeyboards.Build(me.Value)
            : ReplyKeyboards.Fallback();
        await bot.SendMessage(chatId, HelpText(), replyMarkup: kb, cancellationToken: ct);
    }

    private async Task HandleBecomeGuideAsync(
        ITelegramBotClient bot, long chatId, global::Telegram.Bot.Types.User from, CancellationToken ct)
    {
        ApiResult<MeDto> me = await _api.GetMeAsync(from.Id, from, ct);
        if (me.IsSuccess && me.Value?.IsGuide() == true)
        {
            await SendMenuAsync(bot, chatId, from, "Вы уже гид.", ct);
            return;
        }

        ConversationState st = _conversations.Start(from.Id, BecomeGuideConversation.Id, BecomeGuideConversation.StepBio);
        InlineKeyboardMarkup kb = new InlineKeyboardMarkup(new[]
        {
            new[] { InlineKeyboardButton.WithCallbackData("⏭ Пропустить", "conversation:skip") },
            new[] { InlineKeyboardButton.WithCallbackData("❌ Отмена", "conversation:cancel") }
        });
        Message sent = await bot.SendMessage(chatId, "Введите био (или ⏭ Пропустить):", replyMarkup: kb, cancellationToken: ct);
        st.PromptMessageId = sent.MessageId;
    }

    private async Task StartEditFieldAsync(
        ITelegramBotClient bot, long chatId, long telegramId, string field, string prompt, CancellationToken ct)
    {
        ConversationState st = _conversations.Start(telegramId, EditProfileConversation.Id, field);
        InlineKeyboardMarkup kb = new InlineKeyboardMarkup(new[]
        {
            new[] { InlineKeyboardButton.WithCallbackData("❌ Отмена", "conversation:cancel") }
        });
        Message sent = await bot.SendMessage(chatId, prompt, replyMarkup: kb, cancellationToken: ct);
        st.PromptMessageId = sent.MessageId;
    }

    private async Task HandleProfileCardAsync(
        ITelegramBotClient bot, long chatId, global::Telegram.Bot.Types.User from, CancellationToken ct)
    {
        ApiResult<MeDto> me = await _api.GetMeAsync(from.Id, from, ct);
        if (!me.IsSuccess || me.Value is null)
        {
            await bot.SendMessage(chatId, $"Не удалось получить профиль: {me.Error}", cancellationToken: ct);
            return;
        }

        MeDto m = me.Value;
        string roles = string.Join(", ", m.Roles);
        string pub = m.IsProfilePublic ? "✅ публичный" : "🔒 приватный";
        string phone = string.IsNullOrWhiteSpace(m.Phone) ? "—" : m.Phone;
        string email = string.IsNullOrWhiteSpace(m.Email) ? "—" : m.Email;

        string text =
            $"👤 <b>{Escape(m.FullName)}</b> (@{Escape(m.Username)})\n" +
            $"Роли: {Escape(roles)}\n" +
            $"Телефон: {Escape(phone)}\n" +
            $"Email: {Escape(email)}\n" +
            $"Профиль: {pub}";

        InlineKeyboardMarkup kb = new InlineKeyboardMarkup(new[]
        {
            new[]
            {
                InlineKeyboardButton.WithCallbackData("✏️ Имя", "profile:edit:firstName"),
                InlineKeyboardButton.WithCallbackData("✏️ Фамилия", "profile:edit:lastName"),
                InlineKeyboardButton.WithCallbackData("✏️ Телефон", "profile:edit:phone")
            },
            new[]
            {
                InlineKeyboardButton.WithCallbackData("🔒 Приватность", "profile:privacy"),
                InlineKeyboardButton.WithCallbackData("🗑 Удалить аккаунт", "profile:delete")
            }
        });

        await bot.SendMessage(chatId, text, parseMode: ParseMode.Html, replyMarkup: kb, cancellationToken: ct);
    }

    private async Task HandlePingAsync(
        ITelegramBotClient bot, long chatId, global::Telegram.Bot.Types.User from, CancellationToken ct)
    {
        ApiResult<MeDto> me = await _api.GetMeAsync(from.Id, from, ct);
        string text = me.IsSuccess
            ? $"pong\nВы вошли как <b>{me.Value!.Username}</b> (id: <code>{me.Value.Id}</code>)"
            : $"pong\nНо API вернул ошибку: {me.Error} ({me.StatusCode})";
        await bot.SendMessage(chatId, text, parseMode: ParseMode.Html, cancellationToken: ct);
    }

    private async Task SendPrivacyButtonsAsync(
        ITelegramBotClient bot, long chatId, global::Telegram.Bot.Types.User from, CancellationToken ct)
    {
        ApiResult<MeDto> me = await _api.GetMeAsync(from.Id, from, ct);
        string status = me.IsSuccess && me.Value is { } v
            ? (v.IsProfilePublic ? "🌐 публичный" : "🔒 приватный")
            : "неизвестно";

        InlineKeyboardMarkup kb = new InlineKeyboardMarkup(new[]
        {
            new[]
            {
                InlineKeyboardButton.WithCallbackData("Сделать публичным", "privacy:public"),
                InlineKeyboardButton.WithCallbackData("Сделать приватным", "privacy:private")
            }
        });
        await bot.SendMessage(chatId,
            $"Сейчас профиль: <b>{status}</b>\nВыберите действие:",
            parseMode: ParseMode.Html, replyMarkup: kb, cancellationToken: ct);
    }

    private async Task SendDeleteButtonsAsync(ITelegramBotClient bot, long chatId, CancellationToken ct)
    {
        InlineKeyboardMarkup kb = new InlineKeyboardMarkup(new[]
        {
            new[]
            {
                InlineKeyboardButton.WithCallbackData("Да, удалить", "delete:confirm"),
                InlineKeyboardButton.WithCallbackData("Отмена", "delete:cancel")
            }
        });
        await bot.SendMessage(chatId,
            "Вы уверены? Аккаунт будет помечен на удаление. В течение 30 дней можно восстановить.",
            replyMarkup: kb, cancellationToken: ct);
    }

    private static string Escape(string? s)
    {
        return (s ?? string.Empty)
            .Replace("&", "&amp;")
            .Replace("<", "&lt;")
            .Replace(">", "&gt;");
    }

    private static string HelpText()
    {
        return "GuidHub — помощь.\n\n" +
        "👤 Профиль — карточка и редактирование.\n" +
        "⭐ Стать гидом — создать профиль гида.\n" +
        "🧭 География — страны, регионы, города, локации.\n" +
        "🎫 Мои мероприятия — (для гидов) управление.\n" +
        "📅 Заявки — (для гидов) заявки на слоты.\n" +
        "📖 Помощь — этот текст.";
    }
}
