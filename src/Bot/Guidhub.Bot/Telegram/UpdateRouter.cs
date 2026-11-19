using Guidhub.Bot.Api;
using Microsoft.Extensions.Options;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace Guidhub.Bot.Telegram;

public interface IUpdateRouter
{
    Task HandleAsync(ITelegramBotClient bot, Update update, CancellationToken ct);
}

public sealed class UpdateRouter : IUpdateRouter
{
    private readonly IGuidhubApiClient _api;
    private readonly ILogger<UpdateRouter> _log;

    public UpdateRouter(IGuidhubApiClient api, ILogger<UpdateRouter> log)
    {
        _api = api;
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
                    await bot.AnswerCallbackQuery(cb.Id, "В разработке", cancellationToken: ct);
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
                    await HandlePingAsync(bot, chatId, telegramId, ct);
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
        ITelegramBotClient bot, long chatId, long telegramId, CancellationToken ct)
    {
        var me = await _api.GetMeAsync(telegramId, ct);
        var text = me.IsSuccess
            ? $"pong\nВы вошли как <b>{me.Value!.Username}</b> (id: <code>{me.Value.Id}</code>)"
            : $"pong\nНо API вернул ошибку: {me.Error} ({me.StatusCode})";
        await bot.SendMessage(chatId, text, parseMode: ParseMode.Html, cancellationToken: ct);
    }

    private static string HelpText() =>
        "Доступные команды:\n" +
        "/start — начать\n" +
        "/help — помощь\n" +
        "/ping — проверка связи с API\n";
}
