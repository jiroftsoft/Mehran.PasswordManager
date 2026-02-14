using Dapper;
using Mehran.PasswordManager.Core.Interfaces;
using Microsoft.Data.Sqlite;

namespace Mehran.PasswordManager.Infrastructure.Database;

public class SqliteFavoriteRepository : IFavoriteRepository
{
    private const int MaxFavorites = 10;
    private readonly string _connectionString;

    public SqliteFavoriteRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public IReadOnlyList<int> GetFavoriteIds()
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        return conn.Query<int>("SELECT AccountId FROM Favorites ORDER BY SortOrder, AccountId").ToList();
    }

    public void Add(int accountId)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        var count = conn.ExecuteScalar<int>("SELECT COUNT(*) FROM Favorites");
        if (count >= MaxFavorites) return;
        conn.Execute("INSERT OR IGNORE INTO Favorites (AccountId, SortOrder) VALUES (@Id, @Order)",
            new { Id = accountId, Order = count });
    }

    public void Remove(int accountId)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        conn.Execute("DELETE FROM Favorites WHERE AccountId = @Id", new { Id = accountId });
    }

    public bool IsFavorite(int accountId)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        return conn.ExecuteScalar<int>("SELECT COUNT(*) FROM Favorites WHERE AccountId = @Id", new { Id = accountId }) > 0;
    }
}
