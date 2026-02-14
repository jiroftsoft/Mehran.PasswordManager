namespace Mehran.PasswordManager.Core.Models;

public class Account
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Url { get; set; }
    public string? Username { get; set; }
    public string? Password { get; set; }
    public string? Category { get; set; }
    public string? Description { get; set; }
    public string? CreatedAt { get; set; }
    /// <summary>0 = عمومی، 1 = محرمانه (فقط ادمین)</summary>
    public int AccessLevel { get; set; }
}
