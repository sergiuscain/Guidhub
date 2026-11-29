using Guidhub.Bot.Api;
using Guidhub.Bot.Api.Dtos;
using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using Telegram.Bot.Types.ReplyMarkups;

namespace Guidhub.Bot.Telegram.Callbacks;

public sealed class GeographyCallbackHandler : ICallbackHandler
{
    public string Prefix => "geo";

    private readonly IGuidhubApiClient _api;

    public GeographyCallbackHandler(IGuidhubApiClient api)
    {
        _api = api;
    }

    // ---------- entry point из reply-меню ----------

    public async Task SendCountriesAsync(ITelegramBotClient bot, long chatId, User from, CancellationToken ct)
    {
        ApiResult<List<CountryDto>> r = await _api.GetCountriesAsync(from.Id, from, ct);
        if (!r.IsSuccess || r.Value is null)
        {
            await bot.SendMessage(chatId, $"Не удалось загрузить страны: {r.Error}", cancellationToken: ct);
            return;
        }

        if (r.Value.Count == 0)
        {
            await bot.SendMessage(chatId, "🌍 Стран пока нет.", cancellationToken: ct);
            return;
        }

        List<InlineKeyboardButton[]> rows = r.Value
            .Select(c => new[] { InlineKeyboardButton.WithCallbackData(c.Name, $"geo:country:{c.Id}") })
            .ToList();

        await bot.SendMessage(chatId, "🌍 Выберите страну:",
            replyMarkup: new InlineKeyboardMarkup(rows), cancellationToken: ct);
    }

    // ---------- callback dispatch ----------

    public async Task HandleAsync(ITelegramBotClient bot, CallbackQuery cb, string[] args, CancellationToken ct)
    {
        if (cb.From is null || cb.Message is null) return;
        long chatId = cb.Message.Chat.Id;
        int msgId = cb.Message.MessageId;
        User from = cb.From;

        if (args.Length == 0) { await bot.AnswerCallbackQuery(cb.Id, cancellationToken: ct); return; }

        switch (args[0])
        {
            case "countries":
                await EditCountriesAsync(bot, chatId, msgId, from, ct);
                break;

            case "country" when args.Length >= 2 && Guid.TryParse(args[1], out Guid countryId):
                await EditRegionsAsync(bot, chatId, msgId, from, countryId, ct);
                break;

            case "region" when args.Length >= 3 && Guid.TryParse(args[1], out Guid regionId) && Guid.TryParse(args[2], out Guid countryIdFromRegion):
                await EditCitiesAsync(bot, chatId, msgId, from, regionId, countryIdFromRegion, ct);
                break;

            case "city" when args.Length >= 4
                && Guid.TryParse(args[1], out Guid cityId)
                && Guid.TryParse(args[2], out Guid regionIdFromCity)
                && Guid.TryParse(args[3], out Guid countryIdFromCity):
                await EditLocationsAsync(bot, chatId, msgId, from, cityId, regionIdFromCity, countryIdFromCity, ct);
                break;

            case "back" when args.Length >= 2:
                await HandleBackAsync(bot, chatId, msgId, from, args, ct);
                break;

            default:
                await bot.AnswerCallbackQuery(cb.Id, cancellationToken: ct);
                return;
        }

        await bot.AnswerCallbackQuery(cb.Id, cancellationToken: ct);
    }

    private async Task HandleBackAsync(
        ITelegramBotClient bot, long chatId, int msgId, User from, string[] args, CancellationToken ct)
    {
        switch (args[1])
        {
            case "countries":
                await EditCountriesAsync(bot, chatId, msgId, from, ct);
                return;
            case "regions" when args.Length >= 3 && Guid.TryParse(args[2], out Guid cid):
                await EditRegionsAsync(bot, chatId, msgId, from, cid, ct);
                return;
            case "cities" when args.Length >= 4 && Guid.TryParse(args[2], out Guid rid) && Guid.TryParse(args[3], out Guid cid2):
                await EditCitiesAsync(bot, chatId, msgId, from, rid, cid2, ct);
                return;
            default:
                await EditCountriesAsync(bot, chatId, msgId, from, ct);
                return;
        }
    }

    // ---------- screens (edit) ----------

    private async Task EditCountriesAsync(
        ITelegramBotClient bot, long chatId, int msgId, User from, CancellationToken ct)
    {
        ApiResult<List<CountryDto>> r = await _api.GetCountriesAsync(from.Id, from, ct);
        if (!r.IsSuccess || r.Value is null)
        {
            await EditAsync(bot, chatId, msgId, $"Не удалось загрузить страны: {r.Error}", null, ct);
            return;
        }

        if (r.Value.Count == 0)
        {
            await EditAsync(bot, chatId, msgId, "🌍 Стран пока нет.", null, ct);
            return;
        }

        List<InlineKeyboardButton[]> rows = r.Value
            .Select(c => new[] { InlineKeyboardButton.WithCallbackData(c.Name, $"geo:country:{c.Id}") })
            .ToList();

        await EditAsync(bot, chatId, msgId, "🌍 Выберите страну:", new InlineKeyboardMarkup(rows), ct);
    }

    private async Task EditRegionsAsync(
        ITelegramBotClient bot, long chatId, int msgId, User from, Guid countryId, CancellationToken ct)
    {
        ApiResult<List<RegionDto>> r = await _api.GetRegionsAsync(from.Id, from, countryId, ct);
        if (!r.IsSuccess || r.Value is null)
        {
            await EditAsync(bot, chatId, msgId, $"Не удалось загрузить регионы: {r.Error}", null, ct);
            return;
        }

        if (r.Value.Count == 0)
        {
            await EditAsync(bot, chatId, msgId, "📍 Регионов пока нет.",
                new InlineKeyboardMarkup(new[] { new[] { BackToCountriesButton() } }), ct);
            return;
        }

        List<InlineKeyboardButton[]> rows = r.Value
            .Select(reg => new[] { InlineKeyboardButton.WithCallbackData(reg.Name, $"geo:region:{reg.Id}:{countryId}") })
            .ToList();
        rows.Add(new[] { BackToCountriesButton() });

        await EditAsync(bot, chatId, msgId, "📍 Выберите регион:", new InlineKeyboardMarkup(rows), ct);
    }

    private async Task EditCitiesAsync(
        ITelegramBotClient bot, long chatId, int msgId, User from,
        Guid regionId, Guid countryId, CancellationToken ct)
    {
        ApiResult<List<CityDto>> r = await _api.GetCitiesAsync(from.Id, from, regionId, ct);
        if (!r.IsSuccess || r.Value is null)
        {
            await EditAsync(bot, chatId, msgId, $"Не удалось загрузить города: {r.Error}", null, ct);
            return;
        }

        if (r.Value.Count == 0)
        {
            await EditAsync(bot, chatId, msgId, "🏙 Городов пока нет.",
                new InlineKeyboardMarkup(new[]
                {
                    new[] { InlineKeyboardButton.WithCallbackData("⬅️ Назад", $"geo:back:regions:{countryId}") },
                    new[] { BackToCountriesButton() }
                }), ct);
            return;
        }

        List<InlineKeyboardButton[]> rows = r.Value
            .Select(c => new[] { InlineKeyboardButton.WithCallbackData(c.Name, $"geo:city:{c.Id}:{regionId}:{countryId}") })
            .ToList();
        rows.Add(new[] { InlineKeyboardButton.WithCallbackData("⬅️ Назад", $"geo:back:regions:{countryId}") });
        rows.Add(new[] { BackToCountriesButton() });

        await EditAsync(bot, chatId, msgId, "🏙 Выберите город:", new InlineKeyboardMarkup(rows), ct);
    }

    private async Task EditLocationsAsync(
        ITelegramBotClient bot, long chatId, int msgId, User from,
        Guid cityId, Guid regionId, Guid countryId, CancellationToken ct)
    {
        ApiResult<List<LocationDto>> r = await _api.GetLocationsAsync(from.Id, from, cityId, ct);
        if (!r.IsSuccess || r.Value is null)
        {
            await EditAsync(bot, chatId, msgId, $"Не удалось загрузить локации: {r.Error}", null, ct);
            return;
        }

        InlineKeyboardMarkup backKb = new InlineKeyboardMarkup(new[]
        {
            new[] { InlineKeyboardButton.WithCallbackData("⬅️ Назад", $"geo:back:cities:{regionId}:{countryId}") },
            new[] { BackToCountriesButton() }
        });

        if (r.Value.Count == 0)
        {
            await EditAsync(bot, chatId, msgId, "🏞 Локаций в этом городе пока нет.", backKb, ct);
            return;
        }

        string lines = string.Join("\n", r.Value.Select(l => $"• {Escape(l.Name)}"));
        await EditAsync(bot, chatId, msgId, $"🏞 Локации:\n{lines}", backKb, ct);
    }

    // ---------- helpers ----------

    private static InlineKeyboardButton BackToCountriesButton()
    {
        return InlineKeyboardButton.WithCallbackData("🏠 В начало", "geo:countries");
    }

    private static async Task EditAsync(
        ITelegramBotClient bot, long chatId, int msgId, string text,
        InlineKeyboardMarkup? kb, CancellationToken ct)
    {
        try
        {
            await bot.EditMessageText(chatId, msgId, text,
                parseMode: ParseMode.Html, replyMarkup: kb, cancellationToken: ct);
        }
        catch
        {
            await bot.SendMessage(chatId, text, parseMode: ParseMode.Html, replyMarkup: kb, cancellationToken: ct);
        }
    }

    private static string Escape(string? s)
    {
        return (s ?? string.Empty).Replace("&", "&amp;").Replace("<", "&lt;").Replace(">", "&gt;");
    }
}
