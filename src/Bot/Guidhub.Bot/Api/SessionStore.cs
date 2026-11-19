using System.Collections.Concurrent;
using System.Net;

namespace Guidhub.Bot.Api;

public interface ISessionStore
{
    CookieContainer GetOrCreate(long telegramId);
    bool Has(long telegramId);
}

public sealed class SessionStore : ISessionStore
{
    private readonly ConcurrentDictionary<long, CookieContainer> _cookies = new();

    public CookieContainer GetOrCreate(long telegramId) =>
        _cookies.GetOrAdd(telegramId, _ => new CookieContainer());

    public bool Has(long telegramId) => _cookies.ContainsKey(telegramId);
}
