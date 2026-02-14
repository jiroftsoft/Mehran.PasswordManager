using System.Security.Cryptography;
using System.Text;
using Mehran.PasswordManager.Core.Interfaces;

namespace Mehran.PasswordManager.Infrastructure.Security;

public class DpapiSecurityService : ISecurityService
{
    private static readonly byte[] AdditionalEntropy = Encoding.UTF8.GetBytes("Mehran.PasswordManager.Entropy");

    public string Encrypt(string plainText)
    {
        if (string.IsNullOrEmpty(plainText)) return string.Empty;

        var bytes = Encoding.UTF8.GetBytes(plainText);
        var protectedBytes = ProtectedData.Protect(bytes, AdditionalEntropy, DataProtectionScope.CurrentUser);
        return Convert.ToBase64String(protectedBytes);
    }

    public string Decrypt(string encryptedText)
    {
        if (string.IsNullOrEmpty(encryptedText)) return string.Empty;

        try
        {
            var bytes = Convert.FromBase64String(encryptedText);
            var unprotectedBytes = ProtectedData.Unprotect(bytes, AdditionalEntropy, DataProtectionScope.CurrentUser);
            return Encoding.UTF8.GetString(unprotectedBytes);
        }
        catch
        {
            return string.Empty;
        }
    }

    public string HashPassword(string password)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(password));
        return Convert.ToHexString(bytes);
    }

    public bool VerifyPassword(string password, string hash)
    {
        var computed = HashPassword(password);
        return string.Equals(computed, hash, StringComparison.OrdinalIgnoreCase);
    }
}
