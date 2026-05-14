using Corason.Models;

namespace Corason.DataAccess;

public class LogRepository
{
    private readonly string _filePath;

    public LogRepository(string filePath) => _filePath = filePath;

    public void Write(LogEntry entry)
    {
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_filePath)!);
            var line = $"{entry.Time:yyyy-MM-dd HH:mm:ss} - {entry.Username} - {entry.Action}{Environment.NewLine}";
            File.AppendAllText(_filePath, line);
        }
        catch
        {
            // Logging must not break main program execution.
        }
    }
}
