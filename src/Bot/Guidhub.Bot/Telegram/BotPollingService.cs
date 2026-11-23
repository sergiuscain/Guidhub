using Guidhub.Bot.Configuration;
using Microsoft.Extensions.Options;
using Telegram.Bot;
using Telegram.Bot.Polling;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace Guidhub.Bot.Telegram;

public sealed class BotPollingService : BackgroundService
{
    private readonly ITelegramBotClient _bot;
    private readonly IUpdateRouter _router;
    private readonly ILogger<BotPollingService> _log;
    private readonly TelegramOptions _options;

    public BotPollingService(
        ITelegramBotClient bot,
        IUpdateRouter router,
        IOptions<TelegramOptions> options,
        ILogger<BotPollingService> log)
    {
        _bot = bot;
        _router = router;
        _log = log;
        _options = options.Value;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        User me = await _bot.GetMe(stoppingToken);
        _log.LogInformation("Bot started: @{Username} (id {Id})", me.Username, me.Id);

        ReceiverOptions receiverOptions = new ReceiverOptions
        {
            AllowedUpdates = new[] { UpdateType.Message, UpdateType.CallbackQuery }
        };

        _bot.StartReceiving(
            updateHandler: HandleUpdateAsync,
            errorHandler: HandleErrorAsync,
            receiverOptions: receiverOptions,
            cancellationToken: stoppingToken);

        // Ждём остановки хоста
        try { await Task.Delay(Timeout.Infinite, stoppingToken); }
        catch (OperationCanceledException) { /* нормальная остановка */ }
    }

    private Task HandleUpdateAsync(ITelegramBotClient bot, Update update, CancellationToken ct)
    {
        return _router.HandleAsync(bot, update, ct);
    }

    private Task HandleErrorAsync(ITelegramBotClient bot, Exception ex, HandleErrorSource source, CancellationToken ct)
    {
        _log.LogError(ex, "Telegram polling error from {Source}", source);
        return Task.CompletedTask;
    }
}
