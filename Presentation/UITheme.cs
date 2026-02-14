namespace Mehran.PasswordManager.Presentation;

/// <summary>
/// تم و فونت استاندارد برای خوانایی بالا - مناسب منشی‌ها و پرستاران
/// </summary>
public static class UITheme
{
    public const int FontSizeNormal = 11;
    public const int FontSizeLarge = 12;
    public const int FontSizeTitle = 14;

    public static Font FontNormal => new("Tahoma", FontSizeNormal);
    public static Font FontLarge => new("Tahoma", FontSizeLarge);
    public static Font FontTitle => new("Tahoma", FontSizeTitle, FontStyle.Bold);

    public static readonly Color PrimaryColor = Color.FromArgb(21, 101, 192);
    public static readonly Color AccentColor = Color.FromArgb(38, 166, 154);
    public static readonly Color BgColor = Color.FromArgb(248, 250, 252);
    public static readonly Color SidebarColor = Color.FromArgb(227, 242, 253);

    public const int RowHeight = 40;
    public const int ButtonMinHeight = 38;
}
