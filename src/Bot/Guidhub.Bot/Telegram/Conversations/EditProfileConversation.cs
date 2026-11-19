using Guidhub.Bot.Api;
using Guidhub.Bot.Api.Dtos;
using Telegram.Bot;
using Telegram.Bot.Types;

namespace Guidhub.Bot.Telegram.Conversations;

public sealed class EditProfileConversation : IConversationHandler
{
    public const string Id = "edit_profile";
    public string ConversationId => Id;

    private readonly IGuidhubApiClient _api;
    private readonly IConversationStore _store;

    public EditProfileConversation(IGuidhubApiClient api, IConversationStore store)
    {
        _api = api;
        _store = store;
    }

    public async Task HandleStepAsync(
        ITelegramBotClient bot, Message msg, ConversationState state, CancellationToken ct)
    {
        var chatId = msg.Chat.Id;
        var tgUser = msg.From;
        if (tgUser is null) return;

        var text = msg.Text?.Trim() ?? string.Empty;
        var value = text == "/skip" ? null : text;

        switch (state.Step)
        {
            case "firstName":
                if (value is null)
                {
                    await bot.SendMessage(chatId, "Имя обязательно. Введите имя:", cancellationToken: ct);
                    return;
                }
                state.Data["firstName"] = value;
                state.Step = "lastName";
                await bot.SendMessage(chatId, "Введите фамилию (или /skip):", cancellationToken: ct);
                return;

            case "lastName":
                state.Data["lastName"] = value;
                state.Step = "phone";
                await bot.SendMessage(chatId, "Введите телефон (или /skip):", cancellationToken: ct);
                return;

            case "phone":
                state.Data["phone"] = value;
                await FinishAsync(bot, chatId, tgUser, state, ct);
                return;

            default:
                _store.Clear(tgUser.Id);
                await bot.SendMessage(chatId, "Что-то пошло не так, начните заново: /profile", cancellationToken: ct);
                return;
        }
    }

    private async Task FinishAsync(
        ITelegramBotClient bot, long chatId, User tgUser, ConversationState state, CancellationToken ct)
    {
        var me = await _api.GetMeAsync(tgUser.Id, tgUser, ct);
        if (!me.IsSuccess || me.Value is null)
        {
            _store.Clear(tgUser.Id);
            await bot.SendMessage(chatId, $"Не удалось получить профиль: {me.Error}", cancellationToken: ct);
            return;
        }

        var cur = me.Value;
        var req = new UpdateMyProfileRequest(
            UserId: cur.Id,
            FirstName: state.Data.TryGetValue("firstName", out var fn) && fn is string fns ? fns : cur.FirstName,
            LastName: state.Data.TryGetValue("lastName", out var ln) ? ln as string : cur.LastName,
            MiddleName: cur.MiddleName,
            Phone: state.Data.TryGetValue("phone", out var ph) && ph is string phs ? phs : cur.Phone,
            Email: cur.Email,
            DateOfBirth: cur.DateOfBirth,
            BloodType: cur.BloodType,
            IsProfilePublic: cur.IsProfilePublic);

        var upd = await _api.UpdateMeAsync(tgUser.Id, tgUser, req, ct);
        _store.Clear(tgUser.Id);

        if (!upd.IsSuccess)
        {
            await bot.SendMessage(chatId, $"Не удалось сохранить: {upd.Error}", cancellationToken: ct);
            return;
        }

        await bot.SendMessage(chatId, "✅ Профиль обновлён. /me — посмотреть.", cancellationToken: ct);
    }
}
