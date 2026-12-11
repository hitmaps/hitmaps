namespace API.Controllers;

/// <summary>Chooses the homepage background image from configuration.</summary>
public static class HomepageBackground
{
    /// <summary>Image used when no override is configured.</summary>
    public const string DefaultUrl = "https://media.hitmaps.com/img/hitman3/backgrounds/menu_bg.jpg";

    /// <summary>
    /// Returns a https image address that is safe to place in a CSS url().
    /// A blank or unsafe value falls back to <see cref="DefaultUrl"/>.
    /// </summary>
    public static string Resolve(string? configured)
    {
        if (string.IsNullOrWhiteSpace(configured))
            return DefaultUrl;

        var value = configured.Trim();
        if (!Uri.TryCreate(value, UriKind.Absolute, out var uri)
            || uri.Scheme != Uri.UriSchemeHttps
            || uri.UserInfo.Length > 0)
            return DefaultUrl;

        foreach (var character in value)
        {
            if (char.IsWhiteSpace(character) || character is '"' or '\'' or '(' or ')' or '\\' or '<' or '>')
                return DefaultUrl;
        }

        return value;
    }
}
