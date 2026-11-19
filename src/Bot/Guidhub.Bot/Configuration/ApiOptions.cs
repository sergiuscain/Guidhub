namespace Guidhub.Bot.Configuration;

public sealed class ApiOptions
{
    public const string SectionName = "Api";

    public string BaseUrl { get; init; } = string.Empty;
    public bool IgnoreSslErrors { get; init; }
}
