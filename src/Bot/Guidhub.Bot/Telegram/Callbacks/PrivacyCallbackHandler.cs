using Guidhub.Bot.Api;
using Guidhub.Bot.Api.Dtos;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;

namespace Guidhub.Bot.Telegram.Callbacks;

public sealed class PrivacyCallbackHandler : ICallbackHandler
{
    public string Prefix => "privacy";

    private readonly IGuidhubApiClient _api;

    public PrivacyCallbackHandler(IGuidhubApiClient api)
    {
        _api = api;
    }

    public async Task HandleAsync(ITelegramBotClient bot, CallbackQuery cb, string[] args, CancellationToken ct)
    {
        if (cb.From is null || cb.Message is null) return;
        if (args.Length == 0) { await bot.AnswerCallbackQuery(cb.Id, cancellationToken: ct); return; }

        bool isPublic = args[0].Equals("public", StringComparison.OrdinalIgnoreCase);
        ApiResult<MeDto> r = await _api.TogglePrivacyAsync(cb.From.Id, cb.From, isPublic, ct);

        if (!r.IsSuccess || r.Value is null)
        {
            await bot.AnswerCallbackQuery(cb.Id, $"Ошибка: {r.Error}", showAlert: true, cancellationToken: ct);
            return;
        }

        string status = r.Value.IsProfilePublic ? "🌐 публичный" : "🔒 приватный";
        await bot.EditMessageText(
            cb.Message.Chat.Id,
            cb.Message.MessageId,
            $"Приватность профиля: <b>{status}</b>",
            parseMode: ParseMode.Html,
            cancellationToken: ct);

        await bot.AnswerCallbackQuery(cb.Id, "Готово", cancellationToken: ct);
    }
}
