namespace PawRespect.Api.Helpers;

public static class SlugHelper
{
    public static string Generate(string value)
    {
        return value.Trim()
            .ToLowerInvariant()
            .Replace(" ", "-");
    }
}