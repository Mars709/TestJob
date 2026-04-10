using System.Globalization;

namespace Task3.Logs;

public class Format1Parser : IFormatParser
{
    public LogEntry Parse(string line)
    {
        string[] parts = line.Split(new[] { ' ' }, 4);

        if (parts.Length < 3)
            throw new FormatException("Недостаточно данных для Формата 1");

        string datePart = parts[0];
        string timePart = parts[1];
        string levelRaw = parts[2];
        string message = parts.Length > 3 ? parts[3] : string.Empty;

        if (!DateTime.TryParseExact(datePart, "dd.MM.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime date))
            throw new FormatException("Неверный формат даты");

        string? level = LevelNormalizer.Normalize(levelRaw);
        if (level == null)
            throw new FormatException($"Неизвестный уровень логирования: {levelRaw}");

        return new LogEntry
        {
            Date = date,
            TimeOriginal = timePart,
            Level = level,
            Method = "DEFAULT",
            Message = message.Trim()
        };
    }
}