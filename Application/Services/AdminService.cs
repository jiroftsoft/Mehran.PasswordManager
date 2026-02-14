using Mehran.PasswordManager.Core.Interfaces;
using Mehran.PasswordManager.Infrastructure.Database;

namespace Mehran.PasswordManager.Application.Services;

public class AdminService
{
    private readonly ISettingsRepository _settingsRepository;
    private readonly ISecurityService _securityService;
    private readonly ILogRepository _logRepository;

    public AdminService(
        ISettingsRepository settingsRepository,
        ISecurityService securityService,
        ILogRepository logRepository)
    {
        _settingsRepository = settingsRepository;
        _securityService = securityService;
        _logRepository = logRepository;
    }

    public bool VerifyAdminPassword(string password)
    {
        var hash = _settingsRepository.Get(DatabaseInitializer.AdminPasswordKey);
        if (string.IsNullOrEmpty(hash))
        {
            if (string.Equals(password, "admin", StringComparison.Ordinal))
            {
                SetAdminPassword("admin");
                return true;
            }
            return false;
        }
        return _securityService.VerifyPassword(password, hash);
    }

    public void SetAdminPassword(string newPassword)
    {
        var hash = _securityService.HashPassword(newPassword);
        _settingsRepository.Set(DatabaseInitializer.AdminPasswordKey, hash);
        _logRepository.Log("تغییر رمز ادمین");
    }
}
