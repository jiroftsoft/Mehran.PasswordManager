using Mehran.PasswordManager.Core.Interfaces;
using Mehran.PasswordManager.Core.Models;

namespace Mehran.PasswordManager.Application.Services;

public class AccountService
{
    private readonly IAccountRepository _accountRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IFavoriteRepository _favoriteRepository;
    private readonly ISecurityService _securityService;
    private readonly ILogRepository _logRepository;
    private readonly bool _isAdmin;

    public AccountService(
        IAccountRepository accountRepository,
        ICategoryRepository categoryRepository,
        IFavoriteRepository favoriteRepository,
        ISecurityService securityService,
        ILogRepository logRepository,
        bool isAdmin)
    {
        _accountRepository = accountRepository;
        _categoryRepository = categoryRepository;
        _favoriteRepository = favoriteRepository;
        _securityService = securityService;
        _logRepository = logRepository;
        _isAdmin = isAdmin;
    }

    public const string FavoritesCategory = "⭐ علاقه‌مندی";
    public const string ITAssetsCategory = "🖥️ سرورها و VM";

    public IReadOnlyList<Account> GetAccounts(string? category = null, string? search = null)
    {
        var includeConfidential = _isAdmin;
        IReadOnlyList<Account> rawAccounts;
        if (category == FavoritesCategory)
        {
            var ids = _favoriteRepository.GetFavoriteIds();
            rawAccounts = _accountRepository.GetByIds(ids, search, includeConfidential);
        }
        else
        {
            rawAccounts = _accountRepository.GetAll(category, search, includeConfidential);
        }

        return rawAccounts.Select(a => new Account
        {
            Id = a.Id,
            Title = a.Title,
            Url = a.Url,
            Username = a.Username,
            Password = _isAdmin ? SafeDecrypt(a.Password) : "●●●●●●●●",
            Category = a.Category,
            Description = a.Description,
            CreatedAt = a.CreatedAt
        }).ToList();
    }

    public Account? GetAccount(int id)
    {
        var account = _accountRepository.GetById(id);
        if (account == null) return null;
        if (!_isAdmin && account.AccessLevel == 1) return null;

        return new Account
        {
            Id = account.Id,
            Title = account.Title,
            Url = account.Url,
            Username = account.Username,
            Password = _isAdmin ? SafeDecrypt(account.Password) : "●●●●●●●●",
            Category = account.Category,
            Description = account.Description,
            CreatedAt = account.CreatedAt
        };
    }

    public string? GetDecryptedPassword(int id)
    {
        var account = _accountRepository.GetById(id);
        if (account == null || (!_isAdmin && account.AccessLevel == 1)) return null;
        return SafeDecrypt(account.Password);
    }

    private string SafeDecrypt(string? encrypted)
    {
        if (string.IsNullOrEmpty(encrypted)) return "";
        try { return _securityService.Decrypt(encrypted); }
        catch { return ""; }
    }

    public void AddAccount(Account account)
    {
        if (!_isAdmin) throw new UnauthorizedAccessException("فقط ادمین می‌تواند افزودن کند.");

        var encrypted = _securityService.Encrypt(account.Password ?? "");
        var toSave = new Account
        {
            Title = account.Title,
            Url = account.Url,
            Username = account.Username,
            Password = encrypted,
            Category = account.Category,
            Description = account.Description,
            AccessLevel = account.AccessLevel
        };
        EnsureCategoryExists(account.Category, account.AccessLevel);
        _accountRepository.Insert(toSave);
        _logRepository.Log($"افزودن حساب: {account.Title}");
    }

    public void UpdateAccount(Account account)
    {
        if (!_isAdmin) throw new UnauthorizedAccessException("فقط ادمین می‌تواند ویرایش کند.");

        var existing = _accountRepository.GetById(account.Id);
        if (existing == null) return;

        var encrypted = !string.IsNullOrEmpty(account.Password) && account.Password != "●●●●●●●●"
            ? _securityService.Encrypt(account.Password)
            : existing.Password;

        var toSave = new Account
        {
            Id = account.Id,
            Title = account.Title,
            Url = account.Url,
            Username = account.Username,
            Password = encrypted,
            Category = account.Category,
            Description = account.Description,
            CreatedAt = existing.CreatedAt,
            AccessLevel = account.AccessLevel
        };
        EnsureCategoryExists(account.Category, account.AccessLevel);
        _accountRepository.Update(toSave);
        _logRepository.Log($"ویرایش حساب: {account.Title}");
    }

    public void DeleteAccount(int id)
    {
        if (!_isAdmin) throw new UnauthorizedAccessException("فقط ادمین می‌تواند حذف کند.");

        var account = _accountRepository.GetById(id);
        _accountRepository.Delete(id);
        if (account != null)
            _logRepository.Log($"حذف حساب: {account.Title}");
    }

    public IReadOnlyList<string> GetCategories()
    {
        var list = new List<string> { FavoritesCategory };
        var includeConfidential = _isAdmin;
        list.AddRange(_categoryRepository.GetAll(includeConfidential).Select(c => c.Name));
        if (_isAdmin)
            list.Add(ITAssetsCategory);
        return list;
    }

    public bool IsFavorite(int accountId) => _favoriteRepository.IsFavorite(accountId);

    public void AddFavorite(int accountId) => _favoriteRepository.Add(accountId);

    public void RemoveFavorite(int accountId) => _favoriteRepository.Remove(accountId);

    private void EnsureCategoryExists(string? categoryName, int accessLevel = 0)
    {
        if (string.IsNullOrWhiteSpace(categoryName)) return;
        var name = categoryName.Trim();
        var existing = _categoryRepository.GetByName(name);
        if (existing == null)
        {
            try { _categoryRepository.Insert(name, accessLevel); } catch { /* قبلاً اضافه شده */ }
            return;
        }
        if (accessLevel == 1 && existing.AccessLevel == 0)
            try { _categoryRepository.Update(existing.Id, name, 1); } catch { }
    }
}
