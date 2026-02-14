using Mehran.PasswordManager.Core.Models;

namespace Mehran.PasswordManager.Core.Interfaces;

public interface IITAssetRepository
{
    IReadOnlyList<ITAsset> GetAll(string? search = null);
    ITAsset? GetById(int id);
    int Insert(ITAsset asset);
    void Update(ITAsset asset);
    void Delete(int id);
}
