using Mehran.PasswordManager.Core.Models;

namespace Mehran.PasswordManager.Core.Interfaces;

public interface ICategoryRepository
{
    IReadOnlyList<Category> GetAll(bool includeConfidential = false);
    Category? GetById(int id);
    Category? GetByName(string name);
    int Insert(string name, int accessLevel = 0);
    void Update(int id, string name, int accessLevel = -1);
    void Delete(int id);
}
