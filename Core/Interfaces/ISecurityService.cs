namespace Mehran.PasswordManager.Core.Interfaces;

public interface ISecurityService
{
    string Encrypt(string plainText);
    string Decrypt(string encryptedText);
    string HashPassword(string password);
    bool VerifyPassword(string password, string hash);
}
