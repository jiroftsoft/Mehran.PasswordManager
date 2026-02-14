using Dapper;
using Mehran.PasswordManager.Core.Interfaces;
using Mehran.PasswordManager.Core.Models;
using Microsoft.Data.Sqlite;

namespace Mehran.PasswordManager.Infrastructure.Database;

public class SqliteLogRepository : ILogRepository
{
    private readonly string _connectionString;

    public SqliteLogRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public void Log(string action)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        conn.Execute("""
            INSERT INTO Logs (Action, MachineName, CreatedAt)
            VALUES (@Action, @MachineName, @CreatedAt)
            """, new
        {
            Action = action,
            MachineName = Environment.MachineName,
            CreatedAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
        });
    }

    public IReadOnlyList<LogEntry> GetAll(int limit = 100)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        return conn.Query<LogEntry>("""
            SELECT Id, Action, MachineName, CreatedAt FROM Logs
            ORDER BY Id DESC LIMIT @Limit
            """, new { Limit = limit }).ToList();
    }
}
