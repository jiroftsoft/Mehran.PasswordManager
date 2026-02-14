using Mehran.PasswordManager.Infrastructure.ErrorHandling;
using Mehran.PasswordManager.Presentation.Forms;

namespace Mehran.PasswordManager;

static class Program
{
    private static Mutex? _mutex;

    [STAThread]
    static void Main()
    {
        System.Windows.Forms.Application.SetUnhandledExceptionMode(UnhandledExceptionMode.CatchException);
        System.Windows.Forms.Application.ThreadException += (_, e) =>
        {
            SafeGuard.ShowError(e.Exception, "خطای برنامه");
            e.Exception?.ToString();
        };
        AppDomain.CurrentDomain.UnhandledException += (_, e) =>
        {
            if (e.ExceptionObject is Exception ex)
                SafeGuard.ShowError(ex, "خطای بحرانی");
        };

        const string mutexName = "Mehran.PasswordManager.Unique";
        try
        {
            _mutex = new Mutex(true, mutexName, out var createdNew);
            if (!createdNew)
            {
                MessageBox.Show("برنامه قبلاً در حال اجرا است.", "توجه", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
        }
        catch (Exception ex)
        {
            SafeGuard.ShowError(ex, "خطای راه‌اندازی");
            return;
        }

        try
        {
            ApplicationConfiguration.Initialize();
            System.Windows.Forms.Application.Run(new MainForm());
        }
        catch (Exception ex)
        {
            SafeGuard.ShowError(ex, "خطای برنامه");
        }
        finally
        {
            try
            {
                _mutex?.ReleaseMutex();
                _mutex?.Dispose();
            }
            catch { }
        }
    }
}
