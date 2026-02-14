using Dapper;
using Mehran.PasswordManager.Core.Interfaces;
using Mehran.PasswordManager.Core.Models;
using Microsoft.Data.Sqlite;

namespace Mehran.PasswordManager.Infrastructure.Database;

public class SqliteITAssetRepository : IITAssetRepository
{
    private readonly string _connectionString;

    public SqliteITAssetRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public IReadOnlyList<ITAsset> GetAll(string? search = null)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();

        var sql = "SELECT Id, Title, IP, Type, OS, Username, Password, Description FROM ITAssets WHERE 1=1";
        var parameters = new DynamicParameters();

        if (!string.IsNullOrWhiteSpace(search))
        {
            sql += " AND (Title LIKE @Search OR IP LIKE @Search OR Username LIKE @Search OR Description LIKE @Search)";
            parameters.Add("Search", $"%{search}%");
        }

        sql += " ORDER BY Type, Title";

        return conn.Query<ITAsset>(sql, parameters).ToList();
    }

    public ITAsset? GetById(int id)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        return conn.QueryFirstOrDefault<ITAsset>(
            "SELECT Id, Title, IP, Type, OS, Username, Password, Description FROM ITAssets WHERE Id = @Id",
            new { Id = id });
    }

    public int Insert(ITAsset asset)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        conn.Execute("""
            INSERT INTO ITAssets (Title, IP, Type, OS, Username, Password, Description)
            VALUES (@Title, @IP, @Type, @OS, @Username, @Password, @Description)
            """, asset);
        return (int)(long)conn.ExecuteScalar("SELECT last_insert_rowid()")!;
    }

    public void Update(ITAsset asset)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        conn.Execute("""
            UPDATE ITAssets SET Title=@Title, IP=@IP, Type=@Type, OS=@OS, Username=@Username, Password=@Password, Description=@Description
            WHERE Id=@Id
            """, asset);
    }

    public void Delete(int id)
    {
        using var conn = new SqliteConnection(_connectionString);
        conn.Open();
        conn.Execute("DELETE FROM ITAssets WHERE Id = @Id", new { Id = id });
    }
}
