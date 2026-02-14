namespace Mehran.PasswordManager.Core.Models;

public class ITAsset
{
    public int Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? IP { get; set; }
    public string? Type { get; set; }      // سرور، VM، سوئیچ/شبکه
    public string? OS { get; set; }       // Windows، Linux
    public string? Username { get; set; }
    public string? Password { get; set; } // رمزنگاری‌شده در دیتابیس
    public string? Description { get; set; }
}
