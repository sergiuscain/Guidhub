using Guidhub.Bot.Api;
using Guidhub.Bot.Telegram.Callbacks;
using Guidhub.Bot.Telegram.Conversations;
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

        // FSM: если есть активная беседа — отдаём сообщение ей
        if (_conversations.TryGet(telegramId, out var state))
        {
            if (text.Trim() == "/cancel")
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

        if (text.StartsWith('/'))
        {
            var space = text.IndexOf(' ');
            var command = space < 0 ? text : text[..space];
            var payload = space < 0 ? string.Empty : text[(space + 1)..].Trim();

            switch (command)
            {
                case "/start":
                    await HandleStartAsync(bot, chatId, from, payload, ct);
                    return;
                case "/help":
                    await bot.SendMessage(chatId, HelpText(), cancellationToken: ct);
                    return;
                case "/ping":
                    await HandlePingAsync(bot, chatId, from, ct);
                    return;
                case "/me":
                    await HandleMeAsync(bot, chatId, from, ct);
                    return;
                case "/profile":
                    _conversations.Start(telegramId, EditProfileConversation.Id, "firstName");
                    await bot.SendMessage(chatId, "Редактирование профиля.\nВведите имя (или /cancel для отмены):", cancellationToken: ct);
                    return;
                case "/privacy":
                    await HandlePrivacyAsync(bot, chatId, from, ct);
                    return;
                case "/delete_me":
                    await HandleDeleteMeAsync(bot, chatId, ct);
                    return;
                default:
                    await bot.SendMessage(chatId, "Неизвестная команда. /help — список.", cancellationToken: ct);
                    return;
            }
        }

        await bot.SendMessage(chatId, "Я понимаю только команды. /help — список.", cancellationToken: ct);
    }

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
            $"Привет, {from.FirstName}! Я GuidHub.\n/help — список команд.",
            cancellationToken: ct);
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

    private async Task HandleMeAsync(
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

        await bot.SendMessage(chatId, text, parseMode: ParseMode.Html, cancellationToken: ct);
    }

    private async Task HandlePrivacyAsync(
        ITelegramBotClient bot, long chatId, User from, CancellationToken ct)
    {
        // Чтобы показать текущий статус — запросим профиль (best-effort, не блокируем)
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

    private async Task HandleDeleteMeAsync(ITelegramBotClient bot, long chatId, CancellationToken ct)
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
        "Доступные команды:\n" +
        "/start — начать\n" +
        "/help — помощь\n" +
        "/ping — проверка связи с API\n" +
        "/me — мой профиль\n" +
        "/profile — редактировать профиль\n" +
        "/privacy — публичность профиля\n" +
        "/delete_me — удалить аккаунт\n" +
        "/cancel — отменить текущий диалог";
}
