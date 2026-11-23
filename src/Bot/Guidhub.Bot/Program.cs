using Guidhub.Bot.Api;
using Guidhub.Bot.Configuration;
using Guidhub.Bot.Telegram;
using Guidhub.Bot.Telegram.Callbacks;
using Guidhub.Bot.Telegram.Conversations;
using Microsoft.Extensions.Options;
using Telegram.Bot;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddOptions<TelegramOptions>().BindConfiguration(TelegramOptions.SectionName).ValidateOnStart();
builder.Services
    .AddOptions<ApiOptions>().BindConfiguration(ApiOptions.SectionName).ValidateOnStart();
builder.Services
    .AddOptions<AuthOptions>().BindConfiguration(AuthOptions.SectionName).ValidateOnStart();

builder.Services.AddSingleton<ISessionStore, SessionStore>();
builder.Services.AddSingleton<IUpdateRouter, UpdateRouter>();
builder.Services.AddSingleton<IConversationStore, ConversationStore>();
builder.Services.AddSingleton<CallbackRouter>();
builder.Services.AddSingleton<IConversationHandler, EditProfileConversation>();
builder.Services.AddSingleton<ICallbackHandler, PrivacyCallbackHandler>();
builder.Services.AddSingleton<ICallbackHandler, DeleteAccountCallbackHandler>();
builder.Services.AddSingleton<ICallbackHandler, ProfileCallbackHandler>();
builder.Services.AddSingleton<ICallbackHandler, SettingsCallbackHandler>();
builder.Services.AddSingleton<ICallbackHandler, ConversationCallbackHandler>();
builder.Services.AddSingleton<IConversationHandler, BecomeGuideConversation>();
builder.Services.AddSingleton<ICallbackHandler, GuideCallbackHandler>();
builder.Services.AddSingleton<GeographyCallbackHandler>();
builder.Services.AddSingleton<ICallbackHandler>(sp => sp.GetRequiredService<GeographyCallbackHandler>());
builder.Services.AddSingleton<EventsCallbackHandler>();
builder.Services.AddSingleton<ICallbackHandler>(sp => sp.GetRequiredService<EventsCallbackHandler>());
builder.Services.AddSingleton<IConversationHandler, CreateEventConversation>();
builder.Services.AddSingleton<CreateSlotConversation>();
builder.Services.AddSingleton<IConversationHandler>(sp => sp.GetRequiredService<CreateSlotConversation>());
builder.Services.AddSingleton<SlotsCallbackHandler>();
builder.Services.AddSingleton<ICallbackHandler>(sp => sp.GetRequiredService<SlotsCallbackHandler>());


builder.Services.AddHttpClient<IGuidhubApiClient, GuidhubApiClient>((sp, http) =>
{
    ApiOptions opts = sp.GetRequiredService<IOptions<ApiOptions>>().Value;
    http.BaseAddress = new Uri(opts.BaseUrl);
    http.Timeout = TimeSpan.FromSeconds(30);
})
.ConfigurePrimaryHttpMessageHandler(sp =>
{
    ApiOptions opts = sp.GetRequiredService<IOptions<ApiOptions>>().Value;
    HttpClientHandler handler = new HttpClientHandler();
    if (opts.IgnoreSslErrors)
    {
        handler.ServerCertificateCustomValidationCallback =
            HttpClientHandler.DangerousAcceptAnyServerCertificateValidator;
    }
    return handler;
});

builder.Services.AddSingleton<ITelegramBotClient>(sp =>
{
    TelegramOptions opts = sp.GetRequiredService<IOptions<TelegramOptions>>().Value;
    return new TelegramBotClient(opts.BotToken);
});

builder.Services.AddHostedService<BotPollingService>();

WebApplication app = builder.Build();

// Health endpoint для проверки, что процесс жив (не для Telegram)
app.MapGet("/health", () => Results.Ok(new { status = "ok" }));

app.Run();
