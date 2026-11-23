using System.Collections.Concurrent;
using System.Net;

namespace Guidhub.Bot.Api;

public interface ISessionStore
{
    CookieContainer GetOrCreate(long telegramId);
    bool Has(long telegramId);
    void Clear(long telegramId);
}

public sealed class SessionStore : ISessionStore
{
    private readonly ConcurrentDictionary<long, CookieContainer> _cookies = new();

    public CookieContainer GetOrCreate(long telegramId)
    {
        return _cookies.GetOrAdd(telegramId, _ => new CookieContainer());
    }

    public void Clear(long telegramId)
    {
        _cookies.TryRemove(telegramId, out _);
    }

    public bool Has(long telegramId)
    {
        return _cookies.ContainsKey(telegramId);
    }
}
