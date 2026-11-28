namespace Guidhub.Modules.Geography.Domain;

public static class GeographyNormalizer
{
    public static string Normalize(string value)
    {
        return value.Trim().ToLowerInvariant()
            .Replace(" ", "")
            .Replace("-", "")
            .Replace("'", "");
    }
}
