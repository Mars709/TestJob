namespace Task3.Logs;

public interface IFormatParser
{
    public LogEntry Parse(string input);
}