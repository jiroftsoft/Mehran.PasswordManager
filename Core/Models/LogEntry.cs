namespace Mehran.PasswordManager.Core.Models;

public class LogEntry
{
    public int Id { get; set; }
    public string Action { get; set; } = string.Empty;
    public string? MachineName { get; set; }
    public string? CreatedAt { get; set; }
}
