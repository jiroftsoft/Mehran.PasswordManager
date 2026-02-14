using Mehran.PasswordManager.Application.Services;
using Mehran.PasswordManager.Core.Models;
using Mehran.PasswordManager.Infrastructure.ErrorHandling;

namespace Mehran.PasswordManager.Presentation.Forms;

public partial class AdminPanelForm : Form
{
    public AdminPanelForm()
    {
        InitializeComponent();
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        try { LoadLogs(); }
        catch (Exception ex) { SafeGuard.ShowError(ex, "خطا در بارگذاری لاگ‌ها"); }
    }

    private void LoadLogs()
    {
        var logs = AppServiceContext.Instance.LogRepository.GetAll(50);
        dgvLogs.DataSource = logs?.ToList() ?? new List<LogEntry>();
        SetPersianHeaders();
    }

    private void SetPersianHeaders()
    {
        var headers = new Dictionary<string, string>
        {
            ["Id"] = "شناسه",
            ["Action"] = "عمل",
            ["MachineName"] = "نام سیستم",
            ["CreatedAt"] = "زمان"
        };
        foreach (DataGridViewColumn col in dgvLogs.Columns)
            if (headers.TryGetValue(col.Name, out var text))
                col.HeaderText = text;
    }

    private void BtnBackup_Click(object? sender, EventArgs e)
    {
        try
        {
            var backupPath = AppServiceContext.GetBackupPath();
            var backupDir = Path.GetDirectoryName(backupPath)!;
            if (!Directory.Exists(backupDir))
                Directory.CreateDirectory(backupDir);

            var connStr = AppServiceContext.Instance.ConnectionString;
            var dbPath = new Microsoft.Data.Sqlite.SqliteConnectionStringBuilder(connStr).DataSource!;
            File.Copy(dbPath, backupPath);

            AppServiceContext.Instance.LogRepository.Log("بکاپ دیتابیس");
            MessageBox.Show($"بکاپ با موفقیت در مسیر ذخیره شد:\n{backupPath}", "بکاپ", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            SafeGuard.ShowError(ex, "خطا در بکاپ");
        }
    }

    private void BtnChangePassword_Click(object? sender, EventArgs e)
    {
        try
        {
            using var form = new ChangePasswordForm();
            if (form.ShowDialog() == DialogResult.OK)
                MessageBox.Show("رمز عبور با موفقیت تغییر یافت.", "تأیید", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex) { SafeGuard.ShowError(ex, "خطا"); }
    }

    private void BtnCategories_Click(object? sender, EventArgs e)
    {
        try
        {
            using var form = new CategoryManagementForm();
            form.ShowDialog();
        }
        catch (Exception ex) { SafeGuard.ShowError(ex, "خطا"); }
    }

    private void BtnDbSettings_Click(object? sender, EventArgs e)
    {
        try
        {
            using var form = new DatabaseSettingsForm();
            form.ShowDialog();
        }
        catch (Exception ex) { SafeGuard.ShowError(ex, "خطا"); }
    }

    private void BtnSeedSample_Click(object? sender, EventArgs e)
    {
        if (MessageBox.Show(
                "۲۰ حساب نمونه به هر دسته‌بندی اضافه می‌شود.\n\nادامه دهید؟",
                "افزودن داده نمونه",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        try
        {
            var ctx = AppServiceContext.Instance;
            var (added, message) = SampleDataService.SeedSampleData(
                ctx.CategoryRepository,
                ctx.AccountRepository,
                ctx.SecurityService);

            if (added > 0)
                ctx.LogRepository.Log($"افزودن {added} حساب نمونه");

            MessageBox.Show(message, "داده نمونه", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            SafeGuard.ShowError(ex, "خطا");
        }
    }
}
