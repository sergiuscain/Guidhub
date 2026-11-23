namespace Guidhub.Bot.Api;

public sealed record ApiResult<T>(
    bool IsSuccess,
    T? Value,
    string? Error,
    int StatusCode)
{
    public static ApiResult<T> Ok(T value, int statusCode = 200)
    {
        return new(true, value, null, statusCode);
    }

    public static ApiResult<T> Fail(string error, int statusCode)
    {
        return new(false, default, error, statusCode);
    }
}

public sealed record ApiResult(
    bool IsSuccess,
    string? Error,
    int StatusCode)
{
    public static ApiResult Ok(int statusCode = 200)
    {
        return new(true, null, statusCode);
    }

    public static ApiResult Fail(string error, int statusCode)
    {
        return new(false, error, statusCode);
    }
}
