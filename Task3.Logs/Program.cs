using System.Text;

namespace Task3.Logs;

class Program
{
    private static readonly List<IFormatParser> _parsers =
    [
        new Format1Parser(),
        new Format2Parser()
    ];

    static void Main(string[] args)
    {
        string inputFilePath = "input.log";
        string outputFilePath = "output.log";
        string problemsFilePath = "problems.txt";

        if (!File.Exists(inputFilePath))
        {
            Console.WriteLine($"Ошибка: Файл {inputFilePath} не найден.");
            return;
        }

        try
        {
            using var reader = new StreamReader(inputFilePath, Encoding.UTF8);
            using var writer = new StreamWriter(outputFilePath, false, Encoding.UTF8);
            using var problemsWriter = new StreamWriter(problemsFilePath, false, Encoding.UTF8);

            string? line;
            int successCount = 0;
            int errorCount = 0;

            Console.WriteLine("Начало обработки логов...");

            while ((line = reader.ReadLine()) != null)
            {
                line = line.Trim();

                if (string.IsNullOrEmpty(line))
                    continue;

                try
                {
                    
                    LogEntry? entry = ParseLine(line);

                    if (entry != null)
                    {
                        writer.WriteLine(entry.ToString());
                        successCount++;
                    }
                    else
                    {
                        throw new FormatException("Неизвестный формат строки");
                    }
                }
                catch (Exception ex)
                {
                    problemsWriter.WriteLine(line);
                    errorCount++;
                }
            }

            Console.WriteLine("Обработка завершена.");
            Console.WriteLine($"Успешно: {successCount}, Ошибок: {errorCount}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Критическая ошибка: {ex.Message}");
        }
    }

    private static LogEntry? ParseLine(string line)
    {
        if (string.IsNullOrWhiteSpace(line))
            return null;

        foreach (var parser in _parsers)
        {
            try
            {
                return parser.Parse(line);
            }
            catch
            {
                //
            }
        }

        return null;
    }
}