namespace Corason.Models;

public class LogEntry
{
    public DateTime Time { get; set; } = DateTime.Now;
    public string Username { get; set; } = string.Empty;
    public string Action { get; set; } = string.Empty;
}
