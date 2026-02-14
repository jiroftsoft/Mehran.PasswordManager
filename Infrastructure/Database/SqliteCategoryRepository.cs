using Dapper;
using Mehran.PasswordManager.Core.Interfaces;
using Mehran.PasswordManager.Core.Models;
using Microsoft.Data.Sqlite;

namespace Mehran.PasswordManager.Infrastructure.Database;

public class SqliteCategoryRepository : ICategoryRepository
{
    private readonly string _connectionString;

    public SqliteCategoryRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public IReadOnlyList<Category> GetAll(bool includeConfidential = false)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        var sql = includeConfidential
            ? "SELECT Id, Name, COALESCE(AccessLevel,0) AS AccessLevel FROM Categories ORDER BY AccessLevel, Name"
            : "SELECT Id, Name, COALESCE(AccessLevel,0) AS AccessLevel FROM Categories WHERE COALESCE(AccessLevel,0) = 0 ORDER BY Name";
        return conn.Query<Category>(sql).ToList();
    }

    public Category? GetById(int id)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        return conn.QueryFirstOrDefault<Category>("SELECT Id, Name, COALESCE(AccessLevel,0) AS AccessLevel FROM Categories WHERE Id = @Id", new { Id = id });
    }

    public Category? GetByName(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) return null;
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        return conn.QueryFirstOrDefault<Category>("SELECT Id, Name, COALESCE(AccessLevel,0) AS AccessLevel FROM Categories WHERE Name = @Name", new { Name = name.Trim() });
    }

    public int Insert(string name, int accessLevel = 0)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("نام دسته‌بندی الزامی است.", nameof(name));

        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        conn.Execute("INSERT INTO Categories (Name, AccessLevel) VALUES (@Name, @AccessLevel)", new { Name = name.Trim(), AccessLevel = accessLevel });
        return (int)(long)conn.ExecuteScalar("SELECT last_insert_rowid()")!;
    }

    public void Update(int id, string name, int accessLevel = -1)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("نام دسته‌بندی الزامی است.", nameof(name));

        var old = GetById(id);
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        if (old != null && old.Name != name.Trim())
            conn.Execute("UPDATE Accounts SET Category = @NewName WHERE Category = @OldName", new { NewName = name.Trim(), OldName = old.Name });
        if (accessLevel >= 0)
            conn.Execute("UPDATE Categories SET Name = @Name, AccessLevel = @AccessLevel WHERE Id = @Id", new { Name = name.Trim(), AccessLevel = accessLevel, Id = id });
        else
            conn.Execute("UPDATE Categories SET Name = @Name WHERE Id = @Id", new { Name = name.Trim(), Id = id });
    }

    public void Delete(int id)
    {
        var category = GetById(id);
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        if (category != null)
            conn.Execute("UPDATE Accounts SET Category = NULL WHERE Category = @Name", new { Name = category.Name });
        conn.Execute("DELETE FROM Categories WHERE Id = @Id", new { Id = id });
    }
}
