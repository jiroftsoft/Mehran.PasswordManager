using Mehran.PasswordManager.Core.Interfaces;
using Mehran.PasswordManager.Infrastructure.Config;
using Mehran.PasswordManager.Infrastructure.Database;
using Mehran.PasswordManager.Infrastructure.Security;

namespace Mehran.PasswordManager.Application.Services;

public class AppServiceContext
{
    private static AppServiceContext? _instance;
    private static readonly object _lock = new();

    public string ConnectionString { get; }
    public IAccountRepository AccountRepository { get; }
    public IITAssetRepository ITAssetRepository { get; }
    public ICategoryRepository CategoryRepository { get; }
    public IFavoriteRepository FavoriteRepository { get; }
    public ISettingsRepository SettingsRepository { get; }
    public ILogRepository LogRepository { get; }
    public ISecurityService SecurityService { get; }
    public AdminService AdminService { get; }

    public bool IsAdmin { get; set; }

    private AppServiceContext()
    {
        string connStr;
        try
        {
            var dbPath = GetDatabasePath();
            connStr = new Microsoft.Data.Sqlite.SqliteConnectionStringBuilder
            {
                DataSource = dbPath,
                Mode = Microsoft.Data.Sqlite.SqliteOpenMode.ReadWriteCreate
            }.ToString();
            DatabaseInitializer.Initialize(connStr);
        }
        catch (Exception)
        {
            var localPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Mehran.PasswordManager", "Passwords.db");
            try
            {
                var localDir = Path.GetDirectoryName(localPath)!;
                if (!Directory.Exists(localDir)) Directory.CreateDirectory(localDir);
            }
            catch { }
            connStr = new Microsoft.Data.Sqlite.SqliteConnectionStringBuilder
            {
                DataSource = localPath,
                Mode = Microsoft.Data.Sqlite.SqliteOpenMode.ReadWriteCreate
            }.ToString();
            try
            {
                DatabaseInitializer.Initialize(connStr);
            }
            catch
            {
                throw new InvalidOperationException("امکان اتصال به دیتابیس وجود ندارد. مسیر شبکه و دسترسی را بررسی کنید.");
            }
        }

        ConnectionString = connStr;
        AccountRepository = new SqliteAccountRepository(ConnectionString);
        ITAssetRepository = new SqliteITAssetRepository(ConnectionString);
        CategoryRepository = new SqliteCategoryRepository(ConnectionString);
        FavoriteRepository = new SqliteFavoriteRepository(ConnectionString);
        SettingsRepository = new SqliteSettingsRepository(ConnectionString);
        LogRepository = new SqliteLogRepository(ConnectionString);
        SecurityService = new DpapiSecurityService();
        AdminService = new AdminService(SettingsRepository, SecurityService, LogRepository);
        IsAdmin = false;
    }

    public static AppServiceContext Instance
    {
        get
        {
            if (_instance == null)
            {
                lock (_lock)
                {
                    try
                    {
                        _instance ??= new AppServiceContext();
                    }
                    catch (Exception ex)
                    {
                        throw new InvalidOperationException("خطا در بارگذاری برنامه: " + ex.Message, ex);
                    }
                }
            }
            return _instance;
        }
    }

    public AccountService CreateAccountService()
    {
        return new AccountService(AccountRepository, CategoryRepository, FavoriteRepository, SecurityService, LogRepository, IsAdmin);
    }

    private static string GetDatabasePath()
    {
        var configuredPath = AppConfig.GetDatabasePath();
        if (!string.IsNullOrEmpty(configuredPath))
        {
            if (configuredPath.StartsWith(@"\\"))
                return configuredPath;
            try
            {
                var dir = Path.GetDirectoryName(configuredPath);
                if (!string.IsNullOrEmpty(dir) && Directory.Exists(dir))
                    return configuredPath;
            }
            catch { }
        }

        var localPath = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Mehran.PasswordManager",
            "Passwords.db");
        var localDir = Path.GetDirectoryName(localPath)!;
        if (!Directory.Exists(localDir)) Directory.CreateDirectory(localDir);
        return localPath;
    }

    public static string GetBackupPath()
    {
        var backupFolder = AppConfig.GetBackupFolder();
        try
        {
            if (!Directory.Exists(backupFolder))
                Directory.CreateDirectory(backupFolder);
            return Path.Combine(backupFolder, $"Passwords_{DateTime.Now:yyyyMMdd_HHmmss}.db");
        }
        catch
        {
            var localBackup = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "Mehran.PasswordManager", "Backup",
                $"Passwords_{DateTime.Now:yyyyMMdd_HHmmss}.db");
            var dir = Path.GetDirectoryName(localBackup)!;
            if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
            return localBackup;
        }
    }

    public static string GetCurrentDatabasePath()
    {
        try
        {
            var cs = Instance.ConnectionString;
            return new Microsoft.Data.Sqlite.SqliteConnectionStringBuilder(cs).DataSource ?? "";
        }
        catch
        {
            return "";
        }
    }
}
