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

    public IReadOnlyList<Category> GetAll()
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        return conn.Query<Category>("SELECT Id, Name FROM Categories ORDER BY Name").ToList();
    }

    public Category? GetById(int id)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        return conn.QueryFirstOrDefault<Category>("SELECT Id, Name FROM Categories WHERE Id = @Id", new { Id = id });
    }

    public Category? GetByName(string name)
    {
        if (string.IsNullOrWhiteSpace(name)) return null;
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        return conn.QueryFirstOrDefault<Category>("SELECT Id, Name FROM Categories WHERE Name = @Name", new { Name = name.Trim() });
    }

    public int Insert(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("نام دسته‌بندی الزامی است.", nameof(name));

        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        conn.Execute("INSERT INTO Categories (Name) VALUES (@Name)", new { Name = name.Trim() });
        return (int)(long)conn.ExecuteScalar("SELECT last_insert_rowid()")!;
    }

    public void Update(int id, string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("نام دسته‌بندی الزامی است.", nameof(name));

        var old = GetById(id);
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        if (old != null && old.Name != name.Trim())
            conn.Execute("UPDATE Accounts SET Category = @NewName WHERE Category = @OldName", new { NewName = name.Trim(), OldName = old.Name });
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
