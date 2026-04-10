using System.Globalization;

namespace Task3.Logs;

public class LogEntry
{
    public DateTime Date { get; set; }
    public string TimeOriginal { get; set; }
    public string Level { get; set; }
    public string Method { get; set; }
    public string Message { get; set; }

    public override string ToString()
    {
        string dateStr = Date.ToString("dd-MM-yyyy", CultureInfo.InvariantCulture);
            
        return $"{dateStr}\t{TimeOriginal}\t{Level}\t{Method}\t{Message}";
    }
}