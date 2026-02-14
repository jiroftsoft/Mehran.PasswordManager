namespace Mehran.PasswordManager.Core.Models;

public class Category
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    /// <summary>0 = عمومی، 1 = محرمانه (فقط ادمین)</summary>
    public int AccessLevel { get; set; }
}
