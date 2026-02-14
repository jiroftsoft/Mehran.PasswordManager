using Microsoft.Data.Sqlite;

namespace Mehran.PasswordManager.Infrastructure.Database;

public static class DatabaseInitializer
{
    public const string AdminPasswordKey = "AdminPassword";

    public static void Initialize(string connectionString)
    {
        using var connection = new SqliteConnection(connectionString);
        connection.Open();

        var cmd = connection.CreateCommand();
        cmd.CommandText = """
            CREATE TABLE IF NOT EXISTS Accounts (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Title TEXT NOT NULL,
                Url TEXT,
                Username TEXT,
                Password TEXT,
                Category TEXT,
                Description TEXT,
                CreatedAt TEXT
            );

            CREATE TABLE IF NOT EXISTS Categories (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Name TEXT NOT NULL UNIQUE
            );

            CREATE TABLE IF NOT EXISTS Settings (
                Key TEXT PRIMARY KEY,
                Value TEXT
            );

            CREATE TABLE IF NOT EXISTS Favorites (
                AccountId INTEGER PRIMARY KEY,
                SortOrder INTEGER DEFAULT 0,
                FOREIGN KEY (AccountId) REFERENCES Accounts(Id)
            );

            CREATE TABLE IF NOT EXISTS Logs (
                Id INTEGER PRIMARY KEY AUTOINCREMENT,
                Action TEXT,
                MachineName TEXT,
                CreatedAt TEXT
            );

            CREATE INDEX IF NOT EXISTS idx_accounts_category ON Accounts(Category);
            CREATE INDEX IF NOT EXISTS idx_accounts_title ON Accounts(Title);
            """;
        cmd.ExecuteNonQuery();

        MigrateCategoriesFromAccounts(connection);
    }

    private static void MigrateCategoriesFromAccounts(SqliteConnection connection)
    {
        var countCmd = connection.CreateCommand();
        countCmd.CommandText = "SELECT COUNT(*) FROM Categories";
        var count = (long)(countCmd.ExecuteScalar() ?? 0);
        if (count > 0) return;

        var cmd = connection.CreateCommand();
        cmd.CommandText = "INSERT OR IGNORE INTO Categories (Name) SELECT DISTINCT Category FROM Accounts WHERE Category IS NOT NULL AND trim(Category) != ''";
        cmd.ExecuteNonQuery();
    }
}
