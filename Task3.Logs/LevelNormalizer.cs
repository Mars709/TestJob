namespace Task3.Logs;

public static class LevelNormalizer
{
    private static readonly Dictionary<string, string> LevelMap =
        new Dictionary<string, string>(StringComparer.InvariantCultureIgnoreCase)
        {
            { "INFORMATION", "INFO" },
            { "INFO", "INFO" },
            { "WARNING", "WARN" },
            { "WARN", "WARN" },
            { "ERROR", "ERROR" },
            { "DEBUG", "DEBUG" }
        };
    
    public static string? Normalize(string rawLevel)
    {
        if (LevelMap.TryGetValue(rawLevel, out string? normalized))
            return normalized;

        return null;
    }
}