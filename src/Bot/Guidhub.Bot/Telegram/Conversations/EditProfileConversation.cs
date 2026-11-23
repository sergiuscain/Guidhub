using Guidhub.Bot.Api;
using Guidhub.Bot.Api.Dtos;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace Guidhub.Bot.Telegram.Conversations;

public sealed class EditProfileConversation : IConversationHandler
{
    public const string Id = "edit_profile";
    public const string StepFirstName = "firstName";
    public const string StepLastName = "lastName";
    public const string StepPhone = "phone";

    public string ConversationId => Id;

    private readonly IGuidhubApiClient _api;
    private readonly IConversationStore _store;

    public EditProfileConversation(IGuidhubApiClient api, IConversationStore store)
    {
        _api = api;
        _store = store;
    }

    public bool CanSkip(ConversationState state)
    {
        return state.Step is StepLastName or StepPhone;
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

        // Убираем inline-клавиатуру у prompt'а (если он был)
        await TryRemovePromptMarkupAsync(bot, msg.Chat.Id, state, ct);

        string text = msg.Text?.Trim() ?? string.Empty;
        string? value = text == "/skip" ? null : text;

        if (state.Step == StepFirstName && value is null)
        {
            await bot.SendMessage(msg.Chat.Id, "Имя обязательно. Введите имя:", cancellationToken: ct);
            return;
        }

        await ApplyValueAsync(bot, msg.Chat.Id, tgUser.Id, state, value, ct);
    }

    private async Task ApplyValueAsync(
        ITelegramBotClient bot, long chatId, long telegramId,
        ConversationState state, string? value, CancellationToken ct)
    {
        string? field = state.Step switch
        {
            StepFirstName => StepFirstName,
            StepLastName => StepLastName,
            StepPhone => StepPhone,
            _ => null
        };

        if (field is null)
        {
            _store.Clear(telegramId);
            await bot.SendMessage(chatId, "Что-то пошло не так. Откройте профиль заново.", cancellationToken: ct);
            return;
        }

        if (field == StepFirstName && value is null)
        {
            await bot.SendMessage(chatId, "Имя обязательно. Введите имя:", cancellationToken: ct);
            return;
        }

        ApiResult<MeDto> me = await _api.GetMeAsync(telegramId, null, ct);
        if (!me.IsSuccess || me.Value is null)
        {
            _store.Clear(telegramId);
            await bot.SendMessage(chatId, $"Не удалось получить профиль: {me.Error}", cancellationToken: ct);
            return;
        }

        MeDto cur = me.Value;
        UpdateMyProfileRequest req = new UpdateMyProfileRequest(
            UserId: cur.Id,
            FirstName: field == StepFirstName && value is not null ? value : cur.FirstName,
            LastName: field == StepLastName ? value : cur.LastName,
            MiddleName: cur.MiddleName,
            Phone: field == StepPhone && value is not null ? value : cur.Phone,
            Email: cur.Email,
            DateOfBirth: cur.DateOfBirth,
            BloodType: cur.BloodType,
            IsProfilePublic: cur.IsProfilePublic);

        ApiResult<MeDto> upd = await _api.UpdateMeAsync(telegramId, null, req, ct);
        _store.Clear(telegramId);

        if (!upd.IsSuccess)
        {
            await bot.SendMessage(chatId, $"Не удалось сохранить: {upd.Error}", cancellationToken: ct);
            return;
        }

        await bot.SendMessage(chatId, "✅ Сохранено. Откройте 👤 Профиль.", cancellationToken: ct);
    }

    private static async Task TryRemovePromptMarkupAsync(
        ITelegramBotClient bot, long chatId, ConversationState state, CancellationToken ct)
    {
        if (state.PromptMessageId is not { } id) return;
        try
        {
            await bot.EditMessageReplyMarkup(chatId, (int)id, replyMarkup: null, cancellationToken: ct);
        }
        catch { /* сообщение могли удалить — не критично */ }
    }
}
