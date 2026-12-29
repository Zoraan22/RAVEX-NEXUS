namespace Ravex.Nexus.Core;

public static class UrlUtilities
{
    public static string Normalize(string input)
    {
        if (string.IsNullOrWhiteSpace(input))
            return "about:blank";

        var value = input.Trim();
        if (value.Contains("://", StringComparison.Ordinal))
            return value;

        if (value.StartsWith("about:", StringComparison.OrdinalIgnoreCase) ||
            value.StartsWith("file:", StringComparison.OrdinalIgnoreCase) ||
            value.StartsWith("ravex:", StringComparison.OrdinalIgnoreCase))
            return value;

        if (LooksLikeHost(value))
            return "https://" + value;

        return "https://www.google.com/search?q=" + Uri.EscapeDataString(value);
    }

    public static bool LooksLikeHost(string value)
    {
        if (value.Contains(' '))
            return false;

        return value.Equals("localhost", StringComparison.OrdinalIgnoreCase) ||
               value.StartsWith("localhost:", StringComparison.OrdinalIgnoreCase) ||
               value.Contains('.');
    }
}
