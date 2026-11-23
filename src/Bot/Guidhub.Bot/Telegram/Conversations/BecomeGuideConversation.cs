using Guidhub.Bot.Api;
using Guidhub.Bot.Api.Dtos;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.ReplyMarkups;

namespace Guidhub.Bot.Telegram.Conversations;

public sealed class BecomeGuideConversation : IConversationHandler
{
    public const string Id = "become_guide";
    public const string StepBio = "bio";
    public const string StepPaymentDetails = "paymentDetails";

    public string ConversationId => Id;

    private readonly IGuidhubApiClient _api;
    private readonly IConversationStore _store;

    public BecomeGuideConversation(IGuidhubApiClient api, IConversationStore store)
    {
        _api = api;
        _store = store;
    }

    public bool CanSkip(ConversationState state)
    {
        return state.Step == StepBio;
    }

    public Task HandleSkipAsync(
        ITelegramBotClient bot, Message? editFrom, long chatId, long telegramId,
        ConversationState state, CancellationToken ct)
    {
        return ApplyValueAsync(bot, chatId, telegramId, state, value: null, ct);
    }

    public async Task HandleStepAsync(
        ITelegramBotClient bot, Message msg, ConversationState state, CancellationToken ct)
    {
        User? tgUser = msg.From;
        if (tgUser is null) return;

        await TryRemovePromptMarkupAsync(bot, msg.Chat.Id, state, ct);
        string text = msg.Text?.Trim() ?? string.Empty;
        string? value = text == "/skip" ? null : text;

        if (state.Step == StepPaymentDetails && string.IsNullOrWhiteSpace(value))
        {
            await bot.SendMessage(msg.Chat.Id, "Реквизиты обязательны. Введите реквизиты:", cancellationToken: ct);
            return;
        }

        await ApplyValueAsync(bot, msg.Chat.Id, tgUser.Id, state, value, ct);
    }

    private async Task ApplyValueAsync(
        ITelegramBotClient bot, long chatId, long telegramId,
        ConversationState state, string? value, CancellationToken ct)
    {
        if (state.Step == StepBio)
        {
            state.Data["bio"] = value;
            state.Step = StepPaymentDetails;
            await SendPaymentPromptAsync(bot, chatId, state, ct);
            return;
        }

        if (state.Step == StepPaymentDetails)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                await bot.SendMessage(chatId, "Реквизиты обязательны. Введите реквизиты:", cancellationToken: ct);
                return;
            }

            state.Data["paymentDetails"] = value;
            await FinishAsync(bot, chatId, telegramId, state, ct);
            return;
        }

        _store.Clear(telegramId);
        await bot.SendMessage(chatId, "Что-то пошло не так. Начните заново.", cancellationToken: ct);
    }

    private async Task SendPaymentPromptAsync(
        ITelegramBotClient bot, long chatId, ConversationState state, CancellationToken ct)
    {
        InlineKeyboardMarkup kb = new InlineKeyboardMarkup(new[]
        {
            new[] { InlineKeyboardButton.WithCallbackData("❌ Отмена", "conversation:cancel") }
        });
        Message sent = await bot.SendMessage(chatId,
            "Введите реквизиты для оплаты (номер СБП / ссылка / текст):",
            replyMarkup: kb, cancellationToken: ct);
        state.PromptMessageId = sent.MessageId;
    }

    private async Task FinishAsync(
    ITelegramBotClient bot, long chatId, long telegramId, ConversationState state, CancellationToken ct)
    {
        string bio = state.Data.TryGetValue("bio", out object? b) ? b as string ?? string.Empty : string.Empty;
        string payment = state.Data.TryGetValue("paymentDetails", out object? p) ? p as string ?? string.Empty : string.Empty;

        ApiResult r = await _api.BecomeGuideAsync(telegramId, null, new BecomeGuideRequest(bio, payment), ct);
        _store.Clear(telegramId);

        if (!r.IsSuccess)
        {
            string msg = r.StatusCode == 500
                ? "Вы уже гид (или произошла ошибка на сервере)."
                : $"Не удалось: {r.Error}";
            await bot.SendMessage(chatId, msg, cancellationToken: ct);
            return;
        }

        ApiResult<MeDto> me = await _api.GetMeAsync(telegramId, null, ct);
        ReplyKeyboardMarkup kb = me.IsSuccess && me.Value is not null
            ? Guidhub.Bot.Telegram.Keyboards.ReplyKeyboards.Build(me.Value)
            : Guidhub.Bot.Telegram.Keyboards.ReplyKeyboards.Fallback();

        await bot.SendMessage(chatId,
            "🎉 Поздравляем, вы теперь гид!",
            replyMarkup: kb, cancellationToken: ct);
    }

    private static async Task TryRemovePromptMarkupAsync(
        ITelegramBotClient bot, long chatId, ConversationState state, CancellationToken ct)
    {
        if (state.PromptMessageId is not { } id) return;
        try { await bot.EditMessageReplyMarkup(chatId, id, replyMarkup: null, cancellationToken: ct); }
        catch { /* ignore */ }
    }
}
