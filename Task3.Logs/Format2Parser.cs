using System.Globalization;

namespace Task3.Logs;

public class Format2Parser : IFormatParser
{
    public LogEntry Parse(string line)
    {
        string[] parts = line.Split('|', 5);

        // Ожидаем минимум 5 частей: DateTime, Level, ID, Method, Message
        if (parts.Length < 5)
            throw new FormatException("Недостаточно данных для Формата 2");

        // Часть 0: Дата и Время вместе
        string dateTimePart = parts[0].Trim();
        
        string[] dtParts = dateTimePart.Split(new[] { ' ' }, 2);
        if (dtParts.Length != 2)
            throw new FormatException("Неверный формат даты/времени в Формате 2");

        string datePart = dtParts[0];
        string timePart = dtParts[1];

        string levelRaw = parts[1].Trim();
        string method = parts[3].Trim();
        string message = parts[4].Trim();

        if (!DateTime.TryParseExact(datePart, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None,
                out DateTime date))
            throw new FormatException("Неверный формат даты");

        string? level = LevelNormalizer.Normalize(levelRaw);
        if (level == null)
            throw new FormatException($"Неизвестный уровень логирования: {levelRaw}");

        return new LogEntry
        {
            Date = date,
            TimeOriginal = timePart,
            Level = level,
            Method = string.IsNullOrEmpty(method) ? "DEFAULT" : method,
            Message = message
        };
    }
}