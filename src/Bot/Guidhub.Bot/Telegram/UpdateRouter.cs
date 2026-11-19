using Guidhub.Bot.Api;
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
    private readonly ILogger<UpdateRouter> _log;

    public UpdateRouter(
        IGuidhubApiClient api,
        IConversationStore conversations,
        IEnumerable<IConversationHandler> conversationHandlers,
        CallbackRouter callbacks,
        ILogger<UpdateRouter> log)
    {
        _api = api;
        _conversations = conversations;
        _conversationHandlers = conversationHandlers.ToList();
        _callbacks = callbacks;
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
                    await _callbacks.HandleAsync(bot, cb, ct);
                    break;
            }
        }
        catch (Exception ex)
        {
            _log.LogError(ex, "Unhandled error in UpdateRouter");
        }
    }

    private async Task HandleMessageAsync(
        ITelegramBotClient bot, Message msg, string text, CancellationToken ct)
    {
        var chatId = msg.Chat.Id;
        var from = msg.From;
        if (from is null) return;
        var telegramId = from.Id;
        var trimmed = text.Trim();

        // 0) Reply-кнопки — всегда в приоритете, даже если FSM активна
        switch (trimmed)
        {
            case ReplyKeyboards.ProfileButton:
                _conversations.Clear(telegramId);
                await HandleProfileCardAsync(bot, chatId, from, ct);
                return;
            case ReplyKeyboards.SettingsButton:
                _conversations.Clear(telegramId);
                await HandleSettingsAsync(bot, chatId, ct);
                return;
            case ReplyKeyboards.HelpButton:
                _conversations.Clear(telegramId);
                await bot.SendMessage(chatId, HelpText(), replyMarkup: ReplyKeyboards.Main, cancellationToken: ct);
                return;
        }

        // 1) FSM
        if (_conversations.TryGet(telegramId, out var state))
        {
            if (trimmed == "/cancel")
            {
                _conversations.Clear(telegramId);
                await bot.SendMessage(chatId, "Отменено.", cancellationToken: ct);
                return;
            }

            var handler = _conversationHandlers.FirstOrDefault(h => h.ConversationId == state.ConversationId);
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
            var space = trimmed.IndexOf(' ');
            var command = space < 0 ? trimmed : trimmed[..space];
            var payload = space < 0 ? string.Empty : trimmed[(space + 1)..].Trim();

            switch (command)
            {
                case "/start":
                    await HandleStartAsync(bot, chatId, from, payload, ct);
                    return;
                case "/help":
                    await bot.SendMessage(chatId, HelpText(), replyMarkup: ReplyKeyboards.Main, cancellationToken: ct);
                    return;
                case "/ping":
                    await HandlePingAsync(bot, chatId, from, ct);
                    return;
                case "/me":
                    await HandleProfileCardAsync(bot, chatId, from, ct);
                    return;
                case "/profile":
                    var st = _conversations.Start(telegramId, EditProfileConversation.Id, EditProfileConversation.StepFirstName);
                    var kb = new InlineKeyboardMarkup(new[]
                    {
        new[] { InlineKeyboardButton.WithCallbackData("❌ Отмена", "conversation:cancel") }
    });
                    var sent = await bot.SendMessage(chatId, "Введите имя:", replyMarkup: kb, cancellationToken: ct);
                    st.PromptMessageId = sent.MessageId;
                    return;
                case "/privacy":
                    await SendPrivacyButtonsAsync(bot, chatId, from, ct);
                    return;
                case "/delete_me":
                    await SendDeleteButtonsAsync(bot, chatId, ct);
                    return;
                default:
                    await bot.SendMessage(chatId, "Неизвестная команда. Используйте кнопки ниже.", replyMarkup: ReplyKeyboards.Main, cancellationToken: ct);
                    return;
            }
        }

        await bot.SendMessage(chatId, "Используйте кнопки ниже.", replyMarkup: ReplyKeyboards.Main, cancellationToken: ct);
    }

    // ---------- экраны ----------

    private async Task HandleStartAsync(
        ITelegramBotClient bot, long chatId, User from, string payload, CancellationToken ct)
    {
        if (!string.IsNullOrEmpty(payload))
        {
            _log.LogInformation("Start payload from tg {TgId}: {Payload}", from.Id, payload);
            await bot.SendMessage(chatId,
                $"Привет, {from.FirstName}! Payload: <code>{payload}</code>\nЭтот сценарий скоро появится.",
                parseMode: ParseMode.Html, cancellationToken: ct);
            return;
        }

        await bot.SendMessage(chatId,
            $"Привет, {from.FirstName}! Я GuidHub.\nВыберите действие:",
            replyMarkup: ReplyKeyboards.Main, cancellationToken: ct);
    }

    private async Task HandleProfileCardAsync(
        ITelegramBotClient bot, long chatId, User from, CancellationToken ct)
    {
        var me = await _api.GetMeAsync(from.Id, from, ct);
        if (!me.IsSuccess || me.Value is null)
        {
            await bot.SendMessage(chatId, $"Не удалось получить профиль: {me.Error}", cancellationToken: ct);
            return;
        }

        var m = me.Value;
        var roles = string.Join(", ", m.Roles);
        var pub = m.IsProfilePublic ? "✅ публичный" : "🔒 приватный";
        var phone = string.IsNullOrWhiteSpace(m.Phone) ? "—" : m.Phone;
        var email = string.IsNullOrWhiteSpace(m.Email) ? "—" : m.Email;

        var text =
            $"👤 <b>{Escape(m.FullName)}</b> (@{Escape(m.Username)})\n" +
            $"Роли: {Escape(roles)}\n" +
            $"Телефон: {Escape(phone)}\n" +
            $"Email: {Escape(email)}\n" +
            $"Профиль: {pub}";

        var kb = new InlineKeyboardMarkup(new[]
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

    private async Task HandleSettingsAsync(ITelegramBotClient bot, long chatId, CancellationToken ct)
    {
        var kb = new InlineKeyboardMarkup(new[]
        {
            new[] { InlineKeyboardButton.WithCallbackData("🔒 Приватность", "settings:privacy") },
            new[] { InlineKeyboardButton.WithCallbackData("🗑 Удалить аккаунт", "settings:delete") }
        });
        await bot.SendMessage(chatId, "⚙️ Настройки:", replyMarkup: kb, cancellationToken: ct);
    }

    private async Task HandlePingAsync(
        ITelegramBotClient bot, long chatId, User from, CancellationToken ct)
    {
        var me = await _api.GetMeAsync(from.Id, from, ct);
        var text = me.IsSuccess
            ? $"pong\nВы вошли как <b>{me.Value!.Username}</b> (id: <code>{me.Value.Id}</code>)"
            : $"pong\nНо API вернул ошибку: {me.Error} ({me.StatusCode})";
        await bot.SendMessage(chatId, text, parseMode: ParseMode.Html, cancellationToken: ct);
    }

    private async Task SendPrivacyButtonsAsync(
        ITelegramBotClient bot, long chatId, User from, CancellationToken ct)
    {
        var me = await _api.GetMeAsync(from.Id, from, ct);
        var status = me.IsSuccess && me.Value is { } v
            ? (v.IsProfilePublic ? "🌐 публичный" : "🔒 приватный")
            : "неизвестно";

        var kb = new InlineKeyboardMarkup(new[]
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
        var kb = new InlineKeyboardMarkup(new[]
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

    private static string Escape(string? s) =>
        (s ?? string.Empty)
            .Replace("&", "&amp;")
            .Replace("<", "&lt;")
            .Replace(">", "&gt;");

    private static string HelpText() =>
        "GuidHub — помощь.\n\n" +
        "👤 Профиль — карточка профиля и кнопки редактирования.\n" +
        "⚙️ Настройки — приватность и удаление аккаунта.\n" +
        "📖 Помощь — этот текст.\n\n" +
        "В любом диалоге можно отправить /cancel, чтобы отменить ввод.";
}
