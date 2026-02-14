using System.Text.Json;

namespace Mehran.PasswordManager.Infrastructure.Config;

public static class AppConfig
{
    public const string DefaultDbPath = @"\\172.25.5.9\SharedDB\Passwords.db";
    public const string DefaultBackupPath = @"\\172.25.5.9\SharedDB\Backup";

    private static string ConfigPath => Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "Mehran.PasswordManager",
        "config.json");

    public static string GetDatabasePath()
    {
        var config = Load();
        var path = config.DatabasePath?.Trim();
        if (!string.IsNullOrEmpty(path)) return path;
        return DefaultDbPath;
    }

    public static string GetBackupFolder()
    {
        var config = Load();
        var path = config.BackupFolder?.Trim();
        if (!string.IsNullOrEmpty(path)) return path;
        return DefaultBackupPath;
    }

    public static void SetDatabasePath(string path)
    {
        var config = Load();
        config.DatabasePath = path?.Trim() ?? "";
        Save(config);
    }

    public static void SetBackupFolder(string path)
    {
        var config = Load();
        config.BackupFolder = path?.Trim() ?? "";
        Save(config);
    }

    public static string GetSshClientPath()
    {
        var config = Load();
        return config.SshClientPath?.Trim() ?? "";
    }

    public static void SetSshClientPath(string path)
    {
        var config = Load();
        config.SshClientPath = path?.Trim() ?? "";
        Save(config);
    }

    private static ConfigModel Load()
    {
        try
        {
            var json = File.ReadAllText(ConfigPath);
            return JsonSerializer.Deserialize<ConfigModel>(json) ?? new ConfigModel();
        }
        catch
        {
            return new ConfigModel();
        }
    }

    private static void Save(ConfigModel config)
    {
        try
        {
            var dir = Path.GetDirectoryName(ConfigPath)!;
            if (!string.IsNullOrEmpty(dir) && !Directory.Exists(dir))
                Directory.CreateDirectory(dir);
            File.WriteAllText(ConfigPath, JsonSerializer.Serialize(config, new JsonSerializerOptions { WriteIndented = true }));
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("امکان ذخیره تنظیمات نیست: " + ex.Message, ex);
        }
    }

    private class ConfigModel
    {
        public string DatabasePath { get; set; } = "";
        public string BackupFolder { get; set; } = "";
        public string SshClientPath { get; set; } = ""; // مسیر vshare، PuTTY یا سایر کلاینت SSH
    }
}
