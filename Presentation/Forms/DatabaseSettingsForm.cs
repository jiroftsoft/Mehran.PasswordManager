using Mehran.PasswordManager.Infrastructure.Config;
using Mehran.PasswordManager.Infrastructure.ErrorHandling;

namespace Mehran.PasswordManager.Presentation.Forms;

public partial class DatabaseSettingsForm : Form
{
    public DatabaseSettingsForm()
    {
        InitializeComponent();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        try
        {
            txtDbPath.Text = AppConfig.GetDatabasePath();
            txtBackupPath.Text = AppConfig.GetBackupFolder();
            txtSshClient.Text = AppConfig.GetSshClientPath();
        }
        catch (Exception ex)
        {
            SafeGuard.ShowError(ex, "خطا در خواندن تنظیمات");
        }
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        var dbPath = txtDbPath?.Text?.Trim() ?? "";
        var backupPath = txtBackupPath?.Text?.Trim() ?? "";

        if (string.IsNullOrEmpty(dbPath))
        {
            MessageBox.Show("مسیر دیتابیس را وارد کنید.", "توجه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            AppConfig.SetDatabasePath(dbPath);
            if (!string.IsNullOrEmpty(backupPath))
                AppConfig.SetBackupFolder(backupPath);
            AppConfig.SetSshClientPath(txtSshClient?.Text?.Trim() ?? "");

            MessageBox.Show(
                "تنظیمات ذخیره شد.\n\nبرای اعمال تغییرات، برنامه را مجدداً اجرا کنید.",
                "تنظیمات",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            SafeGuard.ShowError(ex, "خطا در ذخیره تنظیمات");
        }
    }
}
