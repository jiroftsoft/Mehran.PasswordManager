using Mehran.PasswordManager.Application.Services;
using Mehran.PasswordManager.Infrastructure.ErrorHandling;

namespace Mehran.PasswordManager.Presentation.Forms;

public partial class ChangePasswordForm : Form
{
    public ChangePasswordForm()
    {
        InitializeComponent();
    }

    private void BtnSave_Click(object? sender, EventArgs e)
    {
        var current = txtCurrent?.Text ?? "";
        var newPass = txtNew?.Text ?? "";
        var confirm = txtConfirm?.Text ?? "";

        if (string.IsNullOrEmpty(current) || string.IsNullOrEmpty(newPass))
        {
            MessageBox.Show("همه فیلدها را پر کنید.", "توجه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (newPass != confirm)
        {
            MessageBox.Show("رمز جدید و تکرار آن یکسان نیستند.", "توجه", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            if (!AppServiceContext.Instance.AdminService.VerifyAdminPassword(current))
            {
                MessageBox.Show("رمز فعلی اشتباه است.", "خطا", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            AppServiceContext.Instance.AdminService.SetAdminPassword(newPass);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            SafeGuard.ShowError(ex, "خطا در تغییر رمز");
        }
    }
}
