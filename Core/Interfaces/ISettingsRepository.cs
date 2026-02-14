namespace Mehran.PasswordManager.Core.Interfaces;

public interface ISettingsRepository
{
    string? Get(string key);
    void Set(string key, string value);
}
