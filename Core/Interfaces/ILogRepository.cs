using Mehran.PasswordManager.Core.Models;

namespace Mehran.PasswordManager.Core.Interfaces;

public interface ILogRepository
{
    void Log(string action);
    IReadOnlyList<LogEntry> GetAll(int limit = 100);
}
