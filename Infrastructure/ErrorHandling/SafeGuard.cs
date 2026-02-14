using System.Diagnostics;

namespace Mehran.PasswordManager.Infrastructure.ErrorHandling;

/// <summary>
/// دفاع در برابر خطا - پیام‌های کاربرپسند و لاگ
/// </summary>
public static class SafeGuard
{
    public static void Execute(Action action, string? errorTitle = "خطا")
    {
        try
        {
            action();
        }
        catch (Exception ex)
        {
            ShowError(ex, errorTitle);
        }
    }

    public static T? Execute<T>(Func<T> func, string? errorTitle = "خطا") where T : class
    {
        try
        {
            return func();
        }
        catch (Exception ex)
        {
            ShowError(ex, errorTitle);
            return null;
        }
    }

    public static T ExecuteOrDefault<T>(Func<T> func, T defaultValue)
    {
        try
        {
            return func();
        }
        catch
        {
            return defaultValue;
        }
    }

    public static void ShowError(Exception ex, string? title = "خطا")
    {
        var msg = GetUserMessage(ex);
        try
        {
            MessageBox.Show(msg, title ?? "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch
        {
            Debug.WriteLine($"SafeGuard: {ex}");
        }
    }

    public static string GetUserMessage(Exception ex)
    {
        return ex switch
        {
            Microsoft.Data.Sqlite.SqliteException se => se.SqliteErrorCode switch
            {
                5 => "دیتابیس قفل است. ممکن است برنامه دیگری در حال استفاده باشد.",
                14 => "نمی‌توان به دیتابیس متصل شد. مسیر شبکه را بررسی کنید.",
                11 => "خطای دیتابیس. فایل ممکن است خراب شده باشد.",
                _ => $"خطای دیتابیس: {se.Message}"
            },
            UnauthorizedAccessException => "دسترسی رد شد. دسترسی پوشه دیتابیس را بررسی کنید.",
            IOException io => io.HResult switch
            {
                -2147024864 => "دیتابیس در حال استفاده است. برنامه دیگر را ببندید.",
                _ => $"خطای فایل: {io.Message}"
            },
            _ when ex.Message.Contains("database is locked") => "دیتابیس قفل است. چند ثانیه صبر کرده و دوباره تلاش کنید.",
            _ when ex.Message.Contains("no such table") => "ساختار دیتابیس ناقص است. با پشتیبانی IT تماس بگیرید.",
            _ when ex.Message.Contains("unable to open") => "امکان باز کردن دیتابیس نیست. مسیر را بررسی کنید.",
            _ when ex.Message.Contains("The system cannot find the file") => "فایل یا مسیر یافت نشد. مسیر دیتابیس را بررسی کنید.",
            _ when ex is System.ComponentModel.Win32Exception => "برنامه درخواستی (مثل مرورگر) قابل اجرا نیست.",
            _ => $"خطا: {ex.Message}"
        };
    }
}
