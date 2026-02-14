using Mehran.PasswordManager.Core.Models;

namespace Mehran.PasswordManager.Core.Interfaces;

public interface ICategoryRepository
{
    IReadOnlyList<Category> GetAll();
    Category? GetById(int id);
    Category? GetByName(string name);
    int Insert(string name);
    void Update(int id, string name);
    void Delete(int id);
}
