using Mehran.PasswordManager.Core.Models;

namespace Mehran.PasswordManager.Core.Interfaces;

public interface IAccountRepository
{
    IReadOnlyList<Account> GetAll(string? category = null, string? search = null, bool includeConfidential = false);
    IReadOnlyList<Account> GetByIds(IEnumerable<int> ids, string? search = null, bool includeConfidential = false);
    Account? GetById(int id);
    int Insert(Account account);
    void Update(Account account);
    void Delete(int id);
}
