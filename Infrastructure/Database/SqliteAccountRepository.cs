using Dapper;
using Mehran.PasswordManager.Core.Interfaces;
using Mehran.PasswordManager.Core.Models;
using Microsoft.Data.Sqlite;

namespace Mehran.PasswordManager.Infrastructure.Database;

public class SqliteAccountRepository : IAccountRepository
{
    private readonly string _connectionString;

    public SqliteAccountRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public IReadOnlyList<Account> GetAll(string? category = null, string? search = null, bool includeConfidential = false)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        var sql = "SELECT Id, Title, Url, Username, Password, Category, Description, CreatedAt, COALESCE(AccessLevel,0) AS AccessLevel FROM Accounts WHERE 1=1";
        var parameters = new DynamicParameters();

        if (!includeConfidential)
        {
            sql += " AND COALESCE(AccessLevel,0) = 0";
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            sql += " AND Category = @Category";
            parameters.Add("Category", category);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            sql += " AND (Title LIKE @Search OR Username LIKE @Search OR Description LIKE @Search)";
            parameters.Add("Search", $"%{search}%");
        }

        sql += " ORDER BY Category, Title";

        return conn.Query<Account>(sql, parameters).ToList();
    }

    public IReadOnlyList<Account> GetByIds(IEnumerable<int> ids, string? search = null, bool includeConfidential = false)
    {
        var idList = ids.ToList();
        if (idList.Count == 0) return [];

        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        var sql = "SELECT Id, Title, Url, Username, Password, Category, Description, CreatedAt, COALESCE(AccessLevel,0) AS AccessLevel FROM Accounts WHERE Id IN @Ids";
        var parameters = new DynamicParameters();
        parameters.Add("Ids", idList);

        if (!includeConfidential)
        {
            sql += " AND COALESCE(AccessLevel,0) = 0";
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            sql += " AND (Title LIKE @Search OR Username LIKE @Search OR Description LIKE @Search)";
            parameters.Add("Search", $"%{search}%");
        }

        var accounts = conn.Query<Account>(sql, parameters).ToList();
        var orderMap = idList.Select((id, i) => (id, i)).ToDictionary(x => x.id, x => x.i);
        return accounts.OrderBy(a => orderMap.GetValueOrDefault(a.Id, 999)).ToList();
    }

    public Account? GetById(int id)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        return conn.QueryFirstOrDefault<Account>(
            "SELECT Id, Title, Url, Username, Password, Category, Description, CreatedAt, COALESCE(AccessLevel,0) AS AccessLevel FROM Accounts WHERE Id = @Id",
            new { Id = id });
    }

    public int Insert(Account account)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        var createdAt = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
        conn.Execute("""
            INSERT INTO Accounts (Title, Url, Username, Password, Category, Description, CreatedAt, AccessLevel)
            VALUES (@Title, @Url, @Username, @Password, @Category, @Description, @CreatedAt, @AccessLevel)
            """, new
        {
            account.Title,
            account.Url,
            account.Username,
            account.Password,
            account.Category,
            account.Description,
            CreatedAt = createdAt,
            AccessLevel = account.AccessLevel
        });

        return (int)(long)conn.ExecuteScalar("SELECT last_insert_rowid()")!;
    }

    public void Update(Account account)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        conn.Execute("""
            UPDATE Accounts SET Title=@Title, Url=@Url, Username=@Username, Password=@Password,
            Category=@Category, Description=@Description, AccessLevel=@AccessLevel WHERE Id=@Id
            """, account);
    }

    public void Delete(int id)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        conn.Execute("DELETE FROM Accounts WHERE Id = @Id", new { Id = id });
    }
}
