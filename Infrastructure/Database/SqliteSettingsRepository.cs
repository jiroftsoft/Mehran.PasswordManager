using Dapper;
using Mehran.PasswordManager.Core.Interfaces;
using Microsoft.Data.Sqlite;

namespace Mehran.PasswordManager.Infrastructure.Database;

public class SqliteSettingsRepository : ISettingsRepository
{
    private readonly string _connectionString;

    public SqliteSettingsRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public string? Get(string key)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        return conn.QueryFirstOrDefault<string?>("SELECT Value FROM Settings WHERE Key = @Key", new { Key = key });
    }

    public void Set(string key, string value)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        conn.Execute("""
            INSERT INTO Settings (Key, Value) VALUES (@Key, @Value)
            ON CONFLICT(Key) DO UPDATE SET Value = @Value
            """, new { Key = key, Value = value });
    }
}
