namespace Mehran.PasswordManager.Core.Interfaces;

public interface IFavoriteRepository
{
    IReadOnlyList<int> GetFavoriteIds();
    void Add(int accountId);
    void Remove(int accountId);
    bool IsFavorite(int accountId);
}
